import { diffKeys, noEffect, Permission, preview } from './preview';

const catalog: Permission[] = [
  ['branch.read', 'Branch'], ['branch.update', 'Branch'], ['role.read', 'Global'],
].map(([key, scopeKind]) => ({key, scopeKind, module: '', moduleName: '', action: '', name: key}));
const at = (key: string, ...branchIds: string[]) => ({scope: 'Branch', branchIds, permissionKeys: [key]});
const as = (scope: string, key: string) => ({scope, permissionKeys: [key]});
const place = (branchId: string | null, key = 'branch.read', remaining: string[] = []) => ({key, branchId, remaining});

describe('TC-010C-02c xem trước quyền', () => {
  it('liệt kê thêm và bỏ theo từng chi nhánh', () => {
    expect(preview([at('branch.read', 'a')], [at('branch.read', 'b'), at('branch.update', 'b')], catalog)).toEqual({
      added: [place('b'), place('b', 'branch.update')], removed: [place('a')], idle: [],
    });
    expect(preview([], [], catalog)).toEqual({added: [], removed: [], idle: []});
  });

  it('không báo bỏ hoặc thêm khi vai trò khác vẫn cho cùng quyền', () => {
    const both = [at('branch.read', 'a', 'b'), at('branch.read', 'a')];
    expect(preview(both, [both[1]], catalog)).toEqual({added: [], removed: [place('b')], idle: []});
    expect(preview([both[1]], both, catalog).added).toEqual([place('b')]);
  });

  it('toàn hệ thống che từng chi nhánh, nêu phần còn lại khi bỏ', () => {
    const all = as('Global', 'branch.read');
    expect(preview([at('branch.read', 'a')], [all, at('branch.read', 'b')], catalog))
      .toEqual({added: [place(null)], removed: [], idle: []});
    expect(preview([all, at('branch.read', 'a')], [all], catalog)).toEqual({added: [], removed: [], idle: []});
    expect(preview([all], [at('branch.read', 'a')], catalog))
      .toEqual({added: [], removed: [place(null, 'branch.read', ['a'])], idle: []});
  });

  it('phạm vi chưa có hiệu lực không tính là thêm quyền', () => {
    const after = [as('Assigned', 'branch.read'), as('Customer', 'branch.update'), at('role.read', 'a')];
    expect(preview([], after, catalog)).toEqual({added: [], removed: [], idle: [
      {key: 'branch.read', reason: noEffect.source}, {key: 'branch.update', reason: noEffect.source},
      {key: 'role.read', reason: noEffect.branch},
    ]});
    expect(preview([], [as('Global', 'role.read')], catalog).added).toEqual([place(null, 'role.read')]);
    expect(preview([as('None', 'branch.read'), at('branch.read')], [], catalog).removed).toEqual([]);
  });

  it('không bỏ sót khóa ngoài danh mục, so ma trận theo tập', () => {
    expect(preview([], [at('x.new', 'a')], catalog).added).toEqual([place('a', 'x.new')]);
    expect(diffKeys(['a', 'b'], ['c', 'b'])).toEqual({added: ['c'], removed: ['a']});
  });
});
