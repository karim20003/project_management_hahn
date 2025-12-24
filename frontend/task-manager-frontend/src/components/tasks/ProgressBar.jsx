import React from 'react';

const ProgressBar = ({ progress }) => {
  const { totalTasks = 0, completedTasks = 0, progressPercentage = 0 } = progress || {};
  const pct = Math.min(100, Math.max(0, progressPercentage));

  return (
    <div className="bg-white rounded-lg shadow-md p-6 mb-6">
      <div className="flex items-center justify-between mb-4">
        <h3 className="text-lg font-semibold">Project Progress</h3>
        <div className="text-sm text-gray-600 font-medium">{completedTasks} / {totalTasks}</div>
      </div>
      <div className="w-full bg-gray-200 rounded-full h-4 overflow-hidden" role="progressbar" aria-valuenow={Math.round(pct)} aria-valuemin="0" aria-valuemax="100" aria-label="Project progress">
        <div
          className="h-4 rounded-full transition-all duration-700 bg-gradient-to-r from-indigo-500 via-indigo-600 to-indigo-700"
          style={{ width: `${pct}%` }}
        />
      </div>
      <div className="mt-2 text-sm text-gray-700 font-semibold">{Math.round(pct)}%</div>
    </div>
  );
};

export default ProgressBar;