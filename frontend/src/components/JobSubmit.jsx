import { useState } from 'react';
import { useJobs } from '../context/JobContext';
import './JobSubmit.css';

const JobSubmit = () => {
  const { submitJob } = useJobs();
  const [formData, setFormData] = useState({
    type: 'DatabaseUpload',
    priority: 'Medium',
    maxRetries: 3,
    parameters: {}
  });
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState('');

  const jobTypes = ['DatabaseUpload', 'CsvConversion', 'PdfGeneration'];

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setMessage('');
    try {
      const result = await submitJob(formData);
      setMessage(`Job submitted successfully! Job ID: ${result.jobId}`);
      setFormData({
        type: 'DatabaseUpload',
        priority: 'Medium',
        maxRetries: 3,
        parameters: {}
      });
    } catch (error) {
      setMessage(`Error: ${error.response?.data?.error || error.message}`);
    } finally {
      setLoading(false);
    }
  };

  const updateParameter = (key, value) => {
    setFormData(prev => ({
      ...prev,
      parameters: {
        ...prev.parameters,
        [key]: value
      }
    }));
  };

  return (
    <div className="job-submit">
      <h2>Submit New Job</h2>
      <form onSubmit={handleSubmit} className="submit-form">
        <div className="form-group">
          <label>Job Type</label>
          <select 
            value={formData.type} 
            onChange={(e) => setFormData({ ...formData, type: e.target.value })}
            required
          >
            {jobTypes.map(type => (
              <option key={type} value={type}>{type}</option>
            ))}
          </select>
        </div>

        <div className="form-group">
          <label>Priority</label>
          <select 
            value={formData.priority} 
            onChange={(e) => setFormData({ ...formData, priority: e.target.value })}
          >
            <option value="Low">Low</option>
            <option value="Medium">Medium</option>
            <option value="High">High</option>
          </select>
        </div>

        <div className="form-group">
          <label>Max Retries</label>
          <input 
            type="number" 
            min="0" 
            max="10" 
            value={formData.maxRetries} 
            onChange={(e) => setFormData({ ...formData, maxRetries: parseInt(e.target.value) })}
          />
        </div>

        <div className="form-group">
          <label>Parameters</label>
          {formData.type === 'DatabaseUpload' && (
            <div className="parameters">
              <input 
                type="number" 
                placeholder="Data Size" 
                onChange={(e) => updateParameter('dataSize', parseInt(e.target.value))}
              />
            </div>
          )}
          {formData.type === 'CsvConversion' && (
            <div className="parameters">
              <input 
                type="text" 
                placeholder="Source Format (e.g., JSON)" 
                onChange={(e) => updateParameter('sourceFormat', e.target.value)}
              />
              <input 
                type="text" 
                placeholder="Target Format (e.g., CSV)" 
                onChange={(e) => updateParameter('targetFormat', e.target.value)}
              />
              <input 
                type="number" 
                placeholder="Rows" 
                onChange={(e) => updateParameter('rows', parseInt(e.target.value))}
              />
            </div>
          )}
          {formData.type === 'PdfGeneration' && (
            <div className="parameters">
              <input 
                type="text" 
                placeholder="Document Type" 
                onChange={(e) => updateParameter('documentType', e.target.value)}
              />
              <input 
                type="number" 
                placeholder="Pages" 
                onChange={(e) => updateParameter('pages', parseInt(e.target.value))}
              />
            </div>
          )}
        </div>

        <button type="submit" disabled={loading}>
          {loading ? 'Submitting...' : 'Submit Job'}
        </button>

        {message && (
          <div className={`message ${message.includes('Error') ? 'error' : 'success'}`}>
            {message}
          </div>
        )}
      </form>
    </div>
  );
};

export default JobSubmit;
