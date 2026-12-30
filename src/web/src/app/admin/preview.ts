// Hàm thuần tính quyền thay đổi trước khi lưu (AC-010C-02). Không gọi API.

export interface Permission {
  key: string; module: string; moduleName: string; action: string; name: string; scopeKind: string;
}
export interface Coverage { scope: string; branchIds?: readonly string[] | null; permissionKeys: readonly string[] }

// branchId null là toàn hệ thống. remaining là chi nhánh vẫn còn quyền sau khi bỏ mức toàn hệ thống.
export interface Change { key: string; branchId: string | null; remaining: string[] }
export interface Idle { key: string; reason: string }
export interface Preview { added: Change[]; removed: Change[]; idle: Idle[] }

export const noEffect = {
  branch: 'Không có hiệu lực ở phạm vi chi nhánh',
  source: 'Chưa có hiệu lực, chờ nghiệp vụ nguồn',
};

export function diffKeys(before: readonly string[], after: readonly string[]) {
  return {
    added: after.filter(key => !before.includes(key)),
    removed: before.filter(key => !after.includes(key)),
  };
}

function reach(grants: readonly Coverage[], key: string, globalOnly: boolean) {
  const held = grants.filter(x => x.permissionKeys.includes(key));
  const all = held.some(x => x.scope === 'Global');
  const branches = globalOnly ? [] : held.filter(x => x.scope === 'Branch').flatMap(x => x.branchIds ?? []);
  return {all, branches: [...new Set(branches)]};
}

export function preview(
  before: readonly Coverage[], after: readonly Coverage[], catalog: readonly Permission[],
): Preview {
  const result: Preview = {added: [], removed: [], idle: []};
  // Theo thứ tự danh mục, khóa ngoài danh mục xếp cuối để không bị bỏ sót.
  const keys = new Set([...catalog.map(x => x.key), ...[...before, ...after].flatMap(x => x.permissionKeys)]);
  for (const key of keys) {
    const globalOnly = catalog.find(x => x.key === key)?.scopeKind === 'Global';
    const old = reach(before, key, globalOnly);
    const next = reach(after, key, globalOnly);
    const change = (branchId: string | null, remaining: string[] = []) => ({key, branchId, remaining});

    if (next.all && !old.all) result.added.push(change(null));
    if (old.all && !next.all) result.removed.push(change(null, next.branches));
    // Mức toàn hệ thống đã phủ mọi chi nhánh nên không liệt kê từng nơi.
    if (!old.all && !next.all) {
      const branches = diffKeys(old.branches, next.branches);
      result.added.push(...branches.added.map(id => change(id)));
      result.removed.push(...branches.removed.map(id => change(id)));
    }

    const held = after.filter(x => x.permissionKeys.includes(key));
    if (globalOnly && held.some(x => x.scope === 'Branch')) result.idle.push({key, reason: noEffect.branch});
    if (held.some(x => x.scope === 'Assigned' || x.scope === 'Customer')) {
      result.idle.push({key, reason: noEffect.source});
    }
  }
  return result;
}
