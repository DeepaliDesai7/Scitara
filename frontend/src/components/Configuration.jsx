import { useState, useEffect } from 'react';
import { useJobs } from '../context/JobContext';
import './Configuration.css';

const Configuration = () => {
  const { getConfiguration, updateConfiguration } = useJobs();
  const [config, setConfig] = useState({
    maxConcurrentJobs: 5,
    maxJobDurationMinutes: 60,
    defaultMaxRetries: 3,
    fairnessWindowSize: 10
  });
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState('');

  useEffect(() => {
    loadConfiguration();
  }, []);

  const loadConfiguration = async () => {
    try {
      const data = await getConfiguration();
      setConfig(data);
    } catch (error) {
      setMessage(`Error loading configuration: ${error.message}`);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setMessage('');
    try {
      await updateConfiguration(config);
      setMessage('Configuration updated successfully!');
    } catch (error) {
      setMessage(`Error: ${error.response?.data?.error || error.message}`);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="configuration">
      <h2>Queue Configuration</h2>
      <form onSubmit={handleSubmit} className="config-form">
        <div className="form-group">
          <label>Max Concurrent Jobs</label>
          <input 
            type="number" 
            min="1" 
            max="50" 
            value={config.maxConcurrentJobs} 
            onChange={(e) => setConfig({ ...config, maxConcurrentJobs: parseInt(e.target.value) })}
            required
          />
        </div>

        <div className="form-group">
          <label>Max Job Duration (minutes)</label>
          <input 
            type="number" 
            min="1" 
            max="1440" 
            value={config.maxJobDurationMinutes} 
            onChange={(e) => setConfig({ ...config, maxJobDurationMinutes: parseInt(e.target.value) })}
            required
          />
        </div>

        <div className="form-group">
          <label>Default Max Retries</label>
          <input 
            type="number" 
            min="0" 
            max="10" 
            value={config.defaultMaxRetries} 
            onChange={(e) => setConfig({ ...config, defaultMaxRetries: parseInt(e.target.value) })}
            required
          />
        </div>

        <div className="form-group">
          <label>Fairness Window Size</label>
          <input 
            type="number" 
            min="1" 
            max="100" 
            value={config.fairnessWindowSize} 
            onChange={(e) => setConfig({ ...config, fairnessWindowSize: parseInt(e.target.value) })}
            required
          />
          <small>Number of jobs to process before checking lower priorities</small>
        </div>

        <button type="submit" disabled={loading}>
          {loading ? 'Saving...' : 'Save Configuration'}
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

export default Configuration;
