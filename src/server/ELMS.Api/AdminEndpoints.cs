using System.Security.Claims;
using Elms.Application;

public static class AdminEndpoints
{
    private const string Write = "admin-write";

    private static string Actor(HttpContext ctx) => ctx.User.FindFirstValue("sub")!;
    private static Caller From(HttpContext ctx) => new(Actor(ctx), ctx.User.FindFirstValue("sid")!, ctx.TraceIdentifier);
    private static IEnumerable<KeyValuePair<string, string[]>> Query(HttpContext ctx) =>
        ctx.Request.Query.Select(p => KeyValuePair.Create(p.Key, p.Value.Select(v => v ?? "").ToArray()));

    // ID không đúng dạng GUID coi là không tồn tại.
    private static Guid Id(string text) => Guid.TryParse(text, out var id) ? id : Guid.Empty;

    private static IResult Reply(HttpContext ctx, Outcome outcome)
    {
        if (outcome.Code is not null) ctx.Items["errorCode"] = outcome.Code;
        if (outcome.Location is not null) return Results.Created(outcome.Location, outcome.Body);
        return outcome.Body is null ? Results.StatusCode(outcome.Status) : Results.Json(outcome.Body, statusCode: outcome.Status);
    }

    private static RouteHandlerBuilder Problems(this RouteHandlerBuilder route, string name, params int[] statuses)
    {
        route.WithName(name);
        foreach (int status in statuses.Prepend(403).Prepend(401)) route.ProducesProblem(status);
        return route;
    }

    // Tham số danh sách khai báo dạng chuỗi để quyền được xét trước hình thức. Lớp Application đọc và kiểm tra.
    public static void MapAdministration(this RouteGroupBuilder api)
    {
        api.MapGet("/users", async (HttpContext ctx, Administration admin, CancellationToken ct, string? page, string? pageSize,
            string? search, string? branchId, string? working, string? sort) => Reply(ctx, await admin.Users(Actor(ctx), Query(ctx), ct)))
            .Problems("Users", 400).Produces<ListPage<UserItem>>();
        api.MapGet("/users/{id}", async (string id, HttpContext ctx, Administration admin) =>
            Reply(ctx, await admin.User(Actor(ctx), Id(id).ToString()))).Problems("User", 404).Produces<UserItem>();
        api.MapPost("/users", async (NewUser body, HttpContext ctx, Administration admin) =>
            Reply(ctx, await admin.CreateUser(From(ctx), body))).RequireRateLimiting(Write)
            .Problems("CreateUser", 400, 409, 429).Produces<UserItem>(201);
        api.MapGet("/users/{id}/roles", async (string id, HttpContext ctx, Administration admin) =>
            Reply(ctx, await admin.Grants(Actor(ctx), Id(id).ToString()))).Problems("UserRoles", 404).Produces<UserGrants>();
        api.MapPut("/users/{id}/roles", async (string id, GrantsInput body, HttpContext ctx, Administration admin) =>
            Reply(ctx, await admin.SaveGrants(From(ctx), Id(id).ToString(), body))).RequireRateLimiting(Write)
            .Problems("UpdateUserRoles", 400, 404, 409, 429).Produces(204);

        api.MapGet("/roles", async (HttpContext ctx, Administration admin, CancellationToken ct, string? page, string? pageSize,
            string? search, string? code, string? sort) => Reply(ctx, await admin.Roles(Actor(ctx), Query(ctx), ct)))
            .Problems("Roles", 400).Produces<ListPage<RoleItem>>();
        api.MapGet("/roles/{id}", async (string id, HttpContext ctx, Administration admin) =>
            Reply(ctx, await admin.Role(Actor(ctx), Id(id).ToString()))).Problems("Role", 404).Produces<RoleItem>();
        api.MapPost("/roles", async (NewRole body, HttpContext ctx, Administration admin) =>
            Reply(ctx, await admin.CreateRole(From(ctx), body))).RequireRateLimiting(Write)
            .Problems("CreateRole", 400, 409, 429).Produces<RoleItem>(201);
        api.MapPut("/roles/{id}", async (string id, RoleRename body, HttpContext ctx, Administration admin) =>
            Reply(ctx, await admin.RenameRole(From(ctx), Id(id).ToString(), body))).RequireRateLimiting(Write)
            .Problems("UpdateRole", 400, 404, 409, 429).Produces(204);
        api.MapGet("/permissions", async (HttpContext ctx, Administration admin) =>
            Reply(ctx, await admin.Catalog(Actor(ctx), ctx.Request.Query.Count != 0)))
            .Problems("Permissions", 400).Produces<PermissionCatalog>();
        api.MapGet("/roles/{id}/permissions", async (string id, HttpContext ctx, Administration admin) =>
            Reply(ctx, await admin.Matrix(Actor(ctx), Id(id).ToString()))).Problems("RolePermissions", 404).Produces<RoleMatrix>();
        api.MapPut("/roles/{id}/permissions", async (string id, MatrixInput body, HttpContext ctx, Administration admin) =>
            Reply(ctx, await admin.SaveMatrix(From(ctx), Id(id).ToString(), body))).RequireRateLimiting(Write)
            .Problems("UpdateRolePermissions", 400, 404, 409, 429).Produces(204);

        api.MapGet("/branches/{id}/edit-version", async (string id, HttpContext ctx, Administration admin) =>
            Reply(ctx, await admin.BranchVersion(Actor(ctx), Id(id)))).Problems("BranchEditVersion", 404).Produces<EditVersion>();
        api.MapPost("/branches/{id}/rename", async (string id, BranchRename body, HttpContext ctx, Administration admin) =>
            Reply(ctx, await admin.RenameBranch(From(ctx), Id(id), body))).RequireRateLimiting(Write)
            .Problems("RenameBranch", 400, 404, 409, 429).Produces(204);
    }

    public static string? Detail(string code) => code switch
    {
        "forbidden" => "Bạn không có quyền thực hiện thao tác này.",
        "not_found" => "Không tìm thấy dữ liệu yêu cầu.",
        "user_name_invalid" => "Tên đăng nhập dài 1 đến 128 ký tự, chỉ gồm chữ Latin không dấu, số và các ký tự - . _ @ +.",
        "user_name_taken" => "Tên đăng nhập đã được dùng.",
        "branch_out_of_scope" => "Chi nhánh quản lý nằm ngoài phạm vi của bạn.",
        "branch_unknown" => "Có chi nhánh không tồn tại.",
        "role_unknown" => "Có vai trò không tồn tại.",
        "role_code_invalid" => "Mã vai trò dài 1 đến 64 ký tự, chỉ gồm chữ Latin không dấu, số, dấu chấm, gạch dưới và gạch nối.",
        "role_code_taken" => "Mã vai trò đã được dùng.",
        "display_name_invalid" or "name_invalid" => "Tên dài 1 đến 150 ký tự và không chứa ký tự điều khiển.",
        "permission_unknown" => "Có quyền không nằm trong danh mục.",
        "duplicate_item" => "Danh sách có mục bị lặp.",
        "scope_required" => "Chọn phạm vi cho từng vai trò.",
        "scope_invalid" => "Phạm vi không hợp lệ.",
        "branch_required" => "Phạm vi chi nhánh cần ít nhất một chi nhánh.",
        "branch_not_allowed" => "Chỉ phạm vi chi nhánh mới nhận danh sách chi nhánh.",
        "too_many_items" => "Tối đa 20 vai trò và 300 chi nhánh trong một lần lưu.",
        "self_grant" => "Bạn không được thay đổi vai trò của chính mình.",
        "self_role" => "Bạn không được sửa quyền của vai trò mình đang giữ.",
        "target_exceeds_authority" => "Người này có quyền ngoài thẩm quyền của bạn.",
        "grant_exceeds_authority" => "Có vai trò hoặc phạm vi ngoài thẩm quyền của bạn.",
        "role_exceeds_authority" => "Vai trò có quyền ngoài thẩm quyền của bạn.",
        "version_conflict" => "Dữ liệu đã được người khác thay đổi. Vui lòng tải lại.",
        "last_global_admin" => "Hệ thống phải còn ít nhất một quản trị toàn cục.",
        "password_required" => "Nhập đầy đủ các trường mật khẩu.",
        "password_too_long" => "Mỗi trường mật khẩu tối đa 1024 ký tự.",
        "password_mismatch" => "Mật khẩu xác nhận chưa khớp.",
        "password_policy" => "Dùng ít nhất 6 ký tự, gồm chữ hoa, chữ thường, số và ký tự đặc biệt.",
        "session_invalid" => "Thông tin xác thực không hợp lệ.",
        "too_many_attempts" => "Quá số lần thử cho phép.",
        _ => null
    };
}

// Lệnh phải có nhật ký riêng khi bị từ chối. Nhận theo phương thức và đường dẫn vì endpoint 415 không có tên.
public sealed record AuditedCommand(string Action, string Resource, Guid? Id)
{
    public bool IsPassword => Action == "auth.password.denied";

    public static AuditedCommand? Find(HttpRequest request)
    {
        string[] path = (request.Path.Value ?? "").ToLowerInvariant().TrimEnd('/').Split('/');
        if (path is not ["", "api", "v1", .. var parts]) return null;
        Guid? id = parts.Length > 1 && Guid.TryParse(parts[1], out var value) ? value : null;
        return (HttpMethods.IsPost(request.Method), HttpMethods.IsPut(request.Method), parts) switch
        {
            (true, _, ["auth", "change-password"]) => new("auth.password.denied", "Account", null),
            (true, _, ["users"]) => new("user.create.denied", "User", null),
            (true, _, ["roles"]) => new("role.create.denied", "Role", null),
            (true, _, ["branches", _, "rename"]) => new("branch.update.denied", "Branch", id),
            (_, true, ["roles", _]) => new("role.update.denied", "Role", id),
            (_, true, ["roles", _, "permissions"]) => new("permission.update.denied", "Role", id),
            (_, true, ["users", _, "roles"]) => new("grant.update.denied", "User", id),
            _ => null
        };
    }
}
