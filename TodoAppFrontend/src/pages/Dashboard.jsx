import { useEffect, useState } from 'react';
import { useAuth } from '../context/AuthContext';
import { todoService } from '../services/todoService';
import { projectService } from '../services/projectService';
import { notificationService } from '../services/notificationService';
import { CheckSquare, FolderKanban, Bell, TrendingUp } from 'lucide-react';
import { Link } from 'react-router-dom';

export default function Dashboard() {
  const { user } = useAuth();
  const [stats, setStats] = useState({
    todos: 0,
    projects: 0,
    notifications: 0,
    completed: 0
  });
  const [recentTodos, setRecentTodos] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [todos, projects, notifications] = await Promise.all([
        todoService.getAll(),
        projectService.getAll(),
        notificationService.getUnread(user.userId)
      ]);

      const completed = todos.filter(t => t.status === 2 || t.status === 3).length;

      setStats({
        todos: todos.length,
        projects: projects.length,
        notifications: notifications.length,
        completed
      });

      setRecentTodos(todos.slice(0, 5));
    } catch (error) {
      console.error('Error loading dashboard data:', error);
    } finally {
      setLoading(false);
    }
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
      <div className="mb-6">
        <h1 className="text-3xl font-bold text-gray-900 mb-2">Dashboard</h1>
        <p className="text-gray-600">Chào mừng trở lại, <span className="font-medium text-gray-900">{user?.fullName || user?.username}</span>!</p>
      </div>

      {/* Stats Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <div className="card">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm font-medium text-gray-600">Tổng công việc</p>
              <p className="text-3xl font-bold text-gray-900 mt-2">{stats.todos}</p>
            </div>
            <div className="w-12 h-12 bg-blue-100 rounded-lg flex items-center justify-center">
              <CheckSquare className="w-6 h-6 text-blue-600" />
            </div>
          </div>
        </div>

        <div className="card">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm font-medium text-gray-600">Dự án</p>
              <p className="text-3xl font-bold text-gray-900 mt-2">{stats.projects}</p>
            </div>
            <div className="w-12 h-12 bg-green-100 rounded-lg flex items-center justify-center">
              <FolderKanban className="w-6 h-6 text-green-600" />
            </div>
          </div>
        </div>

        <div className="card">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm font-medium text-gray-600">Thông báo</p>
              <p className="text-3xl font-bold text-gray-900 mt-2">{stats.notifications}</p>
            </div>
            <div className="w-12 h-12 bg-yellow-100 rounded-lg flex items-center justify-center">
              <Bell className="w-6 h-6 text-yellow-600" />
            </div>
          </div>
        </div>

        <div className="card">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm font-medium text-gray-600">Hoàn thành</p>
              <p className="text-3xl font-bold text-gray-900 mt-2">{stats.completed}</p>
            </div>
            <div className="w-12 h-12 bg-purple-100 rounded-lg flex items-center justify-center">
              <TrendingUp className="w-6 h-6 text-purple-600" />
            </div>
          </div>
        </div>
      </div>

      {/* Recent Todos */}
      <div className="card">
        <div className="flex items-center justify-between mb-4">
          <h2 className="text-xl font-bold text-gray-900">Công việc gần đây</h2>
          <Link to="/todos" className="text-primary-600 hover:text-primary-700 text-sm font-medium">
            Xem tất cả
          </Link>
        </div>
        {recentTodos.length === 0 ? (
          <p className="text-gray-500 text-center py-8">Chưa có công việc nào</p>
        ) : (
          <div className="space-y-3">
            {recentTodos.map((todo) => (
              <div
                key={todo.taskId}
                className="flex items-center justify-between p-4 bg-gray-50 rounded-lg hover:bg-gray-100 transition-colors"
              >
                <div className="flex-1">
                  <h3 className="font-medium text-gray-900">{todo.title}</h3>
                  <p className="text-sm text-gray-500 mt-1">{todo.description}</p>
                </div>
                <div className="ml-4">
                  <span className={`px-3 py-1 rounded-full text-xs font-medium ${
                    todo.status === 2 || todo.status === 3
                      ? 'bg-green-100 text-green-800'
                      : 'bg-yellow-100 text-yellow-800'
                  }`}>
                    {todo.status === 2 || todo.status === 3 ? 'Hoàn thành' : 'Đang làm'}
                  </span>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}

