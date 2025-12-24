import React from 'react';
import { useNavigate } from 'react-router-dom';

const ProjectCard = ({ project, onDelete }) => {
  const navigate = useNavigate();
  const createdDate = project.createdAt ? new Date(project.createdAt).toLocaleDateString() : '';

  return (
    <div className="bg-white rounded-lg shadow-md p-6 hover:shadow-lg transition-shadow transform hover:-translate-y-1">
      <div className="flex justify-between items-start mb-4">
        <div>
          <h3 className="text-xl font-semibold text-gray-800 flex items-center space-x-2">
            <svg className="h-5 w-5 text-indigo-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" d="M8 7V3m8 4V3M3 11h18M5 11v9a1 1 0 001 1h12a1 1 0 001-1v-9" />
            </svg>
            <span>{project.title}</span>
          </h3>
          <p className="text-gray-500 text-sm mt-1 line-clamp-2">{project.description || 'No description'}</p>
        </div>
        <button
          onClick={() => onDelete(project.id)}
          className="text-red-600 hover:text-red-800 text-sm"
          aria-label={`Delete project ${project.title}`}
        >
          <svg className="h-5 w-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" d="M6 6l12 12M6 18L18 6" />
          </svg>
        </button>
      </div>
      <div className="flex items-center justify-between mt-4">
        <button
          onClick={() => navigate(`/project/${project.id}`)}
          className="inline-flex items-center space-x-2 bg-indigo-600 text-white py-2 px-4 rounded-md hover:bg-indigo-700 transition-colors"
        >
          <svg className="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" d="M13 7l5 5-5 5M6 7h.01" />
          </svg>
          <span>View</span>
        </button>
        <div className="text-xs text-gray-400">Created: {createdDate}</div>
      </div>
    </div>
  );
};

export default ProjectCard;