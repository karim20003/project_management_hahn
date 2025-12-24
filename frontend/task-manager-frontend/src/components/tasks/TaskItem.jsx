import React from 'react';

const TaskItem = ({ task, onToggle, onDelete }) => {
  const dueDateObj = task.dueDate ? new Date(task.dueDate) : null;
  const now = new Date();
  const isOverdue = dueDateObj && !task.completed && dueDateObj < now;
  const daysDiff = dueDateObj ? Math.ceil((dueDateObj - now) / (1000 * 60 * 60 * 24)) : null;

  const dueLabel = () => {
    if (!dueDateObj) return null;
    if (isOverdue) {
      const days = Math.ceil((now - dueDateObj) / (1000 * 60 * 60 * 24));
      return <span className="text-xs font-semibold text-red-700">Overdue by {days}d</span>;
    }
    if (daysDiff !== null && daysDiff <= 3) return <span className="text-xs font-semibold text-yellow-800">Due in {daysDiff}d</span>;
    return <span className="text-xs text-gray-500">Due: {dueDateObj.toLocaleDateString()}</span>;
  };

  return (
    <div className={`border rounded-lg p-4 mb-3 transition-shadow ${task.completed ? 'bg-gray-50' : 'bg-white hover:shadow-md'}`}>
      <div className="flex items-start justify-between">
        <div className="flex items-start flex-1">
          <input
            type="checkbox"
            checked={task.completed}
            onChange={() => onToggle(task.id)}
            className="mt-1 mr-3 h-5 w-5 text-indigo-600 focus:ring-indigo-500 border-gray-300 rounded"
            aria-label={`Mark ${task.title} as ${task.completed ? 'incomplete' : 'complete'}`}
          />
          <div className="flex-1">
            <div className="flex items-center justify-between">
              <h4 className={`font-medium ${task.completed ? 'line-through text-gray-500' : 'text-gray-900'}`}>
                {task.title}
              </h4>
              {isOverdue && <span className="ml-3 inline-flex items-center px-2 py-0.5 rounded text-xs bg-red-100 text-red-700">Overdue</span>}
            </div>
            {task.description && (
              <p className="text-sm text-gray-600 mt-1">{task.description}</p>
            )}
            <div className="mt-2 flex items-center space-x-3">
              {dueLabel() && <div>{dueLabel()}</div>}
              <div className="text-xs text-gray-400">Created: {task.createdAt ? new Date(task.createdAt).toLocaleDateString() : '-'}</div>
            </div>
          </div>
        </div>
        <button
          onClick={() => onDelete(task.id)}
          className="text-red-600 hover:text-red-800 ml-4"
          aria-label={`Delete ${task.title}`}
        >
          <svg className="h-5 w-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" d="M6 6l12 12M6 18L18 6"/>
          </svg>
        </button>
      </div>
    </div>
  );
};

export default TaskItem;