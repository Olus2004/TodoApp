import { useEffect, useState } from 'react';
import { todoService } from '../services/todoService';
import { categoryService } from '../services/categoryService';
import { Plus, Edit, Trash2, CheckCircle2 } from 'lucide-react';

export default function Todos() {
  const [todos, setTodos] = useState([]);
  const [categories, setCategories] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editingTodo, setEditingTodo] = useState(null);
  const [formData, setFormData] = useState({
    title: '',
    description: '',
    categoryId: '',
    priority: 1,
    status: 0,
    dueDate: ''
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [todosData, categoriesData] = await Promise.all([
        todoService.getAll(),
        categoryService.getAll()
      ]);
      setTodos(todosData);
      setCategories(categoriesData);
    } catch (error) {
      console.error('Error loading data:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editingTodo) {
        await todoService.update(editingTodo.taskId, formData);
      } else {
        await todoService.create(formData);
      }
      setShowModal(false);
      setEditingTodo(null);
      resetForm();
      loadData();
    } catch (error) {
      console.error('Error saving todo:', error);
      alert('Có lỗi xảy ra khi lưu công việc');
    }
  };

  const handleEdit = (todo) => {
    setEditingTodo(todo);
    setFormData({
      title: todo.title || '',
      description: todo.description || '',
      categoryId: todo.categoryId || '',
      priority: todo.priority || 1,
      status: todo.status || 0,
      dueDate: todo.dueDate ? todo.dueDate.split('T')[0] : ''
    });
    setShowModal(true);
  };

  const handleDelete = async (id) => {
    if (window.confirm('Bạn có chắc chắn muốn xóa công việc này?')) {
      try {
        await todoService.delete(id);
        loadData();
      } catch (error) {
        console.error('Error deleting todo:', error);
        alert('Có lỗi xảy ra khi xóa công việc');
      }
    }
  };

  const resetForm = () => {
    setFormData({
      title: '',
      description: '',
      categoryId: '',
      priority: 1,
      status: 0,
      dueDate: ''
    });
  };

  const getStatusBadge = (status) => {
    const statusMap = {
      0: { label: 'Chưa bắt đầu', color: 'bg-gray-100 text-gray-800' },
      1: { label: 'Đang làm', color: 'bg-yellow-100 text-yellow-800' },
      2: { label: 'Hoàn thành', color: 'bg-green-100 text-green-800' },
      3: { label: 'Đã đóng', color: 'bg-blue-100 text-blue-800' }
    };
    const statusInfo = statusMap[status] || statusMap[0];
    return (
      <span className={`px-2 py-1 rounded-full text-xs font-medium ${statusInfo.color}`}>
        {statusInfo.label}
      </span>
    );
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600"></div>
      </div>
    );
  }

  return (
    <div className="space-y-6 w-full">
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 mb-6">
        <div>
          <h1 className="text-3xl font-bold text-gray-900 mb-2">Công việc</h1>
          <p className="text-gray-600">Quản lý tất cả công việc của bạn</p>
        </div>
        <button
          onClick={() => {
            resetForm();
            setEditingTodo(null);
            setShowModal(true);
          }}
          className="btn btn-primary flex items-center"
        >
          <Plus className="w-5 h-5 mr-2" />
          Thêm công việc
        </button>
      </div>

      <div className="card">
        {todos.length === 0 ? (
          <p className="text-gray-500 text-center py-12">Chưa có công việc nào</p>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="border-b border-gray-200">
                  <th className="text-left py-3 px-4 font-medium text-gray-700">Tiêu đề</th>
                  <th className="text-left py-3 px-4 font-medium text-gray-700">Danh mục</th>
                  <th className="text-left py-3 px-4 font-medium text-gray-700">Trạng thái</th>
                  <th className="text-left py-3 px-4 font-medium text-gray-700">Ưu tiên</th>
                  <th className="text-left py-3 px-4 font-medium text-gray-700">Hạn chót</th>
                  <th className="text-right py-3 px-4 font-medium text-gray-700">Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {todos.map((todo) => (
                  <tr key={todo.taskId} className="border-b border-gray-100 hover:bg-gray-50">
                    <td className="py-3 px-4">
                      <div>
                        <p className="font-medium text-gray-900">{todo.title}</p>
                        {todo.description && (
                          <p className="text-sm text-gray-500 mt-1">{todo.description}</p>
                        )}
                      </div>
                    </td>
                    <td className="py-3 px-4 text-gray-600">
                      {todo.category?.categoryName || '-'}
                    </td>
                    <td className="py-3 px-4">{getStatusBadge(todo.status)}</td>
                    <td className="py-3 px-4">
                      <span className={`px-2 py-1 rounded text-xs font-medium ${
                        todo.priority === 3 ? 'bg-red-100 text-red-800' :
                        todo.priority === 2 ? 'bg-orange-100 text-orange-800' :
                        'bg-blue-100 text-blue-800'
                      }`}>
                        {todo.priority === 3 ? 'Cao' : todo.priority === 2 ? 'Trung bình' : 'Thấp'}
                      </span>
                    </td>
                    <td className="py-3 px-4 text-gray-600">
                      {todo.dueDate ? new Date(todo.dueDate).toLocaleDateString('vi-VN') : '-'}
                    </td>
                    <td className="py-3 px-4">
                      <div className="flex items-center justify-end space-x-2">
                        <button
                          onClick={() => handleEdit(todo)}
                          className="p-2 text-blue-600 hover:bg-blue-50 rounded-lg"
                        >
                          <Edit className="w-4 h-4" />
                        </button>
                        <button
                          onClick={() => handleDelete(todo.taskId)}
                          className="p-2 text-red-600 hover:bg-red-50 rounded-lg"
                        >
                          <Trash2 className="w-4 h-4" />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* Modal */}
      {showModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-lg max-w-2xl w-full max-h-[90vh] overflow-y-auto">
            <div className="p-6">
              <h2 className="text-2xl font-bold text-gray-900 mb-4">
                {editingTodo ? 'Chỉnh sửa công việc' : 'Thêm công việc mới'}
              </h2>
              <form onSubmit={handleSubmit} className="space-y-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-2">
                    Tiêu đề *
                  </label>
                  <input
                    type="text"
                    value={formData.title}
                    onChange={(e) => setFormData({ ...formData, title: e.target.value })}
                    required
                    className="input"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-2">
                    Mô tả
                  </label>
                  <textarea
                    value={formData.description}
                    onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                    rows={4}
                    className="input"
                  />
                </div>
                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Danh mục
                    </label>
                    <select
                      value={formData.categoryId}
                      onChange={(e) => setFormData({ ...formData, categoryId: e.target.value })}
                      className="input"
                    >
                      <option value="">Chọn danh mục</option>
                      {categories.map((cat) => (
                        <option key={cat.categoryId} value={cat.categoryId}>
                          {cat.categoryName}
                        </option>
                      ))}
                    </select>
                  </div>
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Ưu tiên
                    </label>
                    <select
                      value={formData.priority}
                      onChange={(e) => setFormData({ ...formData, priority: parseInt(e.target.value) })}
                      className="input"
                    >
                      <option value={1}>Thấp</option>
                      <option value={2}>Trung bình</option>
                      <option value={3}>Cao</option>
                    </select>
                  </div>
                </div>
                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Trạng thái
                    </label>
                    <select
                      value={formData.status}
                      onChange={(e) => setFormData({ ...formData, status: parseInt(e.target.value) })}
                      className="input"
                    >
                      <option value={0}>Chưa bắt đầu</option>
                      <option value={1}>Đang làm</option>
                      <option value={2}>Hoàn thành</option>
                      <option value={3}>Đã đóng</option>
                    </select>
                  </div>
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Hạn chót
                    </label>
                    <input
                      type="date"
                      value={formData.dueDate}
                      onChange={(e) => setFormData({ ...formData, dueDate: e.target.value })}
                      className="input"
                    />
                  </div>
                </div>
                <div className="flex justify-end space-x-3 pt-4">
                  <button
                    type="button"
                    onClick={() => {
                      setShowModal(false);
                      setEditingTodo(null);
                      resetForm();
                    }}
                    className="btn btn-secondary"
                  >
                    Hủy
                  </button>
                  <button type="submit" className="btn btn-primary">
                    {editingTodo ? 'Cập nhật' : 'Tạo mới'}
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

