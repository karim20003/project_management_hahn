import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import Navbar from '../components/layout/Navbar';
import TaskList from '../components/tasks/TaskList';
import CreateTaskModal from '../components/tasks/CreateTaskModal';
import ProgressBar from '../components/tasks/ProgressBar';
import {
  getProject,
  getTasks,
  createTask,
  toggleTaskComplete,
  deleteTask,
  getProjectProgress,
} from '../services/api';
import toast from 'react-hot-toast';

const ProjectDetailPage = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const [project, setProject] = useState(null);
  const [tasks, setTasks] = useState([]);
  const [progress, setProgress] = useState(null);
  const [loading, setLoading] = useState(true);
  const [isModalOpen, setIsModalOpen] = useState(false);

  useEffect(() => {
    fetchProjectData();
  }, [id]);

  const fetchProjectData = async () => {
    try {
      const [projectRes, tasksRes, progressRes] = await Promise.all([
        getProject(id),
        getTasks(id, { page: 1, pageSize: 50 }), // Get more tasks for now
        getProjectProgress(id),
      ]);
      setProject(projectRes.data);
      setTasks(tasksRes.data.tasks || tasksRes.data); // Handle both old and new format
      setProgress(progressRes.data);
    } catch (error) {
      console.error('Error fetching project data:', error);
      // Error is handled by API interceptor
    } finally {
      setLoading(false);
    }
  };

  const handleCreateTask = async (data) => {
    try {
      await createTask(id, data);
      toast.success('Task created successfully!');
      fetchProjectData();
      setIsModalOpen(false);
    } catch (error) {
      console.error('Error creating task:', error);
      // Error is handled by API interceptor
    }
  };

  const handleToggleTask = async (taskId) => {
    try {
      await toggleTaskComplete(taskId);
      toast.success('Task status updated!');
      fetchProjectData();
    } catch (error) {
      console.error('Error toggling task:', error);
      // Error is handled by API interceptor
    }
  };

  const handleDeleteTask = async (taskId) => {
    if (window.confirm('Are you sure you want to delete this task?')) {
      try {
        await deleteTask(taskId);
        toast.success('Task deleted successfully!');
        fetchProjectData();
      } catch (error) {
        console.error('Error deleting task:', error);
        // Error is handled by API interceptor
      }
    }
  };

  if (loading) {
    return (
      <div className="min-h-screen bg-gray-50">
        <Navbar />
        <div className="text-center py-12">Loading...</div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50">
      <Navbar />
      <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <button
          onClick={() => navigate('/dashboard')}
          className="text-indigo-600 hover:text-indigo-800 mb-4 flex items-center"
        >
          ← Back to Projects
        </button>

        <div className="bg-white rounded-lg shadow-md p-6 mb-6">
          <h2 className="text-3xl font-bold text-gray-900 mb-2">{project?.title}</h2>
          <p className="text-gray-600">{project?.description || 'No description'}</p>
        </div>

        {progress && <ProgressBar progress={progress} />}

        <div className="bg-white rounded-lg shadow-md p-6">
          <div className="flex justify-between items-center mb-6">
            <h3 className="text-2xl font-bold text-gray-900">Tasks</h3>
            <button
              onClick={() => setIsModalOpen(true)}
              className="bg-indigo-600 text-white px-4 py-2 rounded-md hover:bg-indigo-700 transition-colors"
            >
              + Add Task
            </button>
          </div>
          <TaskList
            tasks={tasks}
            onToggle={handleToggleTask}
            onDelete={handleDeleteTask}
            loading={false}
          />
        </div>
      </div>
      <CreateTaskModal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        onCreate={handleCreateTask}
      />
    </div>
  );
};

export default ProjectDetailPage;