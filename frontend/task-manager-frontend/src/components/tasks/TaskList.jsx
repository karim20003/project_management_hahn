import React from 'react';
import TaskItem from './TaskItem';

const SkeletonTask = () => (
  <div className="border rounded-lg p-4 mb-3 animate-pulse">
    <div className="h-4 bg-gray-200 rounded w-1/3 mb-2" />
    <div className="h-3 bg-gray-200 rounded w-full" />
  </div>
);

const TaskList = ({ tasks, onToggle, onDelete, loading }) => {
  if (loading) {
    return (
      <div>
        <SkeletonTask />
        <SkeletonTask />
        <SkeletonTask />
      </div>
    );
  }

  if (!tasks || tasks.length === 0) {
    return (
      <div className="text-center py-8 text-gray-500">
        <svg className="mx-auto h-12 w-12 text-gray-300 mb-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
          <path strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" d="M9 12h6m-3-3v6m-9 6h18M5 7h14l-1 9H6L5 7z" />
        </svg>
        <div className="text-lg">No tasks yet</div>
        <div className="text-sm text-gray-400">Use the "Add Task" button to create your first task.</div>
      </div>
    );
  }

  return (
    <div className="space-y-3">
      {tasks.map((task) => (
        <TaskItem
          key={task.id}
          task={task}
          onToggle={onToggle}
          onDelete={onDelete}
        />
      ))}
    </div>
  );
};

export default TaskList;