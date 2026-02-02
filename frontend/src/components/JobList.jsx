import { useState, useEffect } from 'react';
import { useJobs } from '../context/JobContext';
import './JobList.css';

const JobList = () => {
  const { jobs, fetchJobs, startJob, stopJob, resumeJob } = useJobs();
  const [selectedPriority, setSelectedPriority] = useState(null);
  const [autoRefresh, setAutoRefresh] = useState(true);

  useEffect(() => {
    fetchJobs(selectedPriority);
    const interval = setInterval(() => {
      if (autoRefresh) {
        fetchJobs(selectedPriority);
      }
    }, 2000);
    return () => clearInterval(interval);
  }, [selectedPriority, autoRefresh]);

  const getStatusColor = (status) => {
    switch (status) {
      case 'Completed': return '#4caf50';
      case 'Running': return '#2196f3';
      case 'Failed': return '#f44336';
      case 'DeadLetter': return '#9e9e9e';
      case 'Cancelled': return '#ff9800';
      case 'Suspended': return '#ffc107';
      default: return '#757575';
    }
  };

  const getPriorityColor = (priority) => {
    switch (priority) {
      case 'High': return '#f44336';
      case 'Medium': return '#ff9800';
      case 'Low': return '#4caf50';
      default: return '#757575';
    }
  };

  const handleAction = async (jobId, action) => {
    try {
      if (action === 'start') await startJob(jobId);
      else if (action === 'stop') await stopJob(jobId);
      else if (action === 'resume') await resumeJob(jobId);
      await fetchJobs(selectedPriority);
    } catch (error) {
      alert(`Error: ${error.response?.data?.error || error.message}`);
    }
  };

  return (
    <div className="job-list">
      <div className="job-list-header">
        <h2>Job Queue</h2>
        <div className="job-list-controls">
          <select 
            value={selectedPriority || ''} 
            onChange={(e) => setSelectedPriority(e.target.value || null)}
          >
            <option value="">All Priorities</option>
            <option value="High">High</option>
            <option value="Medium">Medium</option>
            <option value="Low">Low</option>
          </select>
          <label>
            <input 
              type="checkbox" 
              checked={autoRefresh} 
              onChange={(e) => setAutoRefresh(e.target.checked)}
            />
            Auto Refresh
          </label>
          <button onClick={() => fetchJobs(selectedPriority)}>Refresh</button>
        </div>
      </div>
      <div className="job-table-container">
        <table className="job-table">
          <thead>
            <tr>
              <th>ID</th>
              <th>Type</th>
              <th>Priority</th>
              <th>Status</th>
              <th>Progress</th>
              <th>Created</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {jobs.map(job => (
              <tr key={job.id}>
                <td className="job-id">{job.id.substring(0, 8)}...</td>
                <td>{job.type}</td>
                <td>
                  <span 
                    className="priority-badge" 
                    style={{ backgroundColor: getPriorityColor(job.priority) }}
                  >
                    {job.priority}
                  </span>
                </td>
                <td>
                  <span 
                    className="status-badge" 
                    style={{ backgroundColor: getStatusColor(job.status) }}
                  >
                    {job.status}
                  </span>
                </td>
                <td>
                  <div className="progress-bar">
                    <div 
                      className="progress-fill" 
                      style={{ width: `${job.progress || 0}%` }}
                    />
                    <span className="progress-text">{job.progress || 0}%</span>
                  </div>
                </td>
                <td>{new Date(job.createdAt).toLocaleString()}</td>
                <td>
                  <div className="action-buttons">
                    {job.status === 'Suspended' || job.status === 'Pending' ? (
                      <button onClick={() => handleAction(job.id, 'start')}>Start</button>
                    ) : null}
                    {job.status === 'Running' ? (
                      <button onClick={() => handleAction(job.id, 'stop')}>Stop</button>
                    ) : null}
                    {job.status === 'Suspended' ? (
                      <button onClick={() => handleAction(job.id, 'resume')}>Resume</button>
                    ) : null}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        {jobs.length === 0 && (
          <div className="no-jobs">No jobs found</div>
        )}
      </div>
    </div>
  );
};

export default JobList;
