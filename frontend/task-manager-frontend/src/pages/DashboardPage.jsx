import React, { useState, useEffect } from 'react';
import Navbar from '../components/layout/Navbar';
import ProjectList from '../components/projects/ProjectList';
import CreateProjectModal from '../components/projects/CreateProjectModal';
import { getProjects, createProject, deleteProject } from '../services/api';
import toast from 'react-hot-toast';

const DashboardPage = () => {
  const [projects, setProjects] = useState([]);
  const [loading, setLoading] = useState(true);
  const [isModalOpen, setIsModalOpen] = useState(false);

  useEffect(() => {
    fetchProjects();
  }, []);

  const fetchProjects = async () => {
    try {
      const response = await getProjects();
      setProjects(response.data);
    } catch (error) {
      console.error('Error fetching projects:', error);
      // Error is handled by API interceptor
    } finally {
      setLoading(false);
    }
  };

  const handleCreateProject = async (data) => {
    try {
      await createProject(data);
      toast.success('Project created successfully!');
      fetchProjects();
      setIsModalOpen(false);
    } catch (error) {
      console.error('Error creating project:', error);
      // Error is handled by API interceptor
    }
  };

  const handleDeleteProject = async (id) => {
    if (window.confirm('Are you sure you want to delete this project?')) {
      try {
        await deleteProject(id);
        toast.success('Project deleted successfully!');
        fetchProjects();
      } catch (error) {
        console.error('Error deleting project:', error);
        // Error is handled by API interceptor
      }
    }
  };

  return (
    <div className="min-h-screen bg-gray-50">
      <Navbar />
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <div className="flex justify-between items-center mb-8">
          <h2 className="text-3xl font-bold text-gray-900">My Projects</h2>
          <button
            onClick={() => setIsModalOpen(true)}
            className="bg-indigo-600 text-white px-6 py-2 rounded-md hover:bg-indigo-700 transition-colors"
          >
            + New Project
          </button>
        </div>
        <ProjectList
          projects={projects}
          onDelete={handleDeleteProject}
          loading={loading}
        />
      </div>
      <CreateProjectModal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        onCreate={handleCreateProject}
      />
    </div>
  );
};

export default DashboardPage;