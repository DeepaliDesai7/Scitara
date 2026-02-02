import { createContext, useContext, useState, useEffect } from 'react';
import { HubConnectionBuilder } from '@microsoft/signalr';
import axios from 'axios';

const JobContext = createContext();

const API_BASE_URL = 'http://localhost:5000';

export const JobProvider = ({ children }) => {
  const [jobs, setJobs] = useState([]);
  const [connection, setConnection] = useState(null);

  useEffect(() => {
    const newConnection = new HubConnectionBuilder()
      .withUrl(`${API_BASE_URL}/hubs/jobs`)
      .withAutomaticReconnect()
      .build();

    newConnection.start()
      .then(() => {
        console.log('SignalR Connected');
        setConnection(newConnection);
      })
      .catch(err => console.error('SignalR Connection Error: ', err));

    newConnection.on('JobUpdate', (job) => {
      setJobs(prev => {
        const index = prev.findIndex(j => j.id === job.id);
        if (index >= 0) {
          const updated = [...prev];
          updated[index] = job;
          return updated;
        }
        return [...prev, job];
      });
    });

    return () => {
      newConnection.stop();
    };
  }, []);

  const fetchJobs = async (priority = null) => {
    try {
      const url = priority 
        ? `${API_BASE_URL}/list/${priority}`
        : `${API_BASE_URL}/list`;
      const response = await axios.get(url);
      setJobs(response.data);
    } catch (error) {
      console.error('Error fetching jobs:', error);
    }
  };

  const submitJob = async (jobData) => {
    try {
      const response = await axios.post(`${API_BASE_URL}/submit`, jobData);
      await fetchJobs();
      return response.data;
    } catch (error) {
      console.error('Error submitting job:', error);
      throw error;
    }
  };

  const getJobStatus = async (jobId) => {
    try {
      const response = await axios.get(`${API_BASE_URL}/status/${jobId}`);
      return response.data;
    } catch (error) {
      console.error('Error getting job status:', error);
      throw error;
    }
  };

  const startJob = async (jobId) => {
    try {
      await axios.post(`${API_BASE_URL}/status/${jobId}/start`);
      await fetchJobs();
    } catch (error) {
      console.error('Error starting job:', error);
      throw error;
    }
  };

  const stopJob = async (jobId) => {
    try {
      await axios.post(`${API_BASE_URL}/status/${jobId}/stop`);
      await fetchJobs();
    } catch (error) {
      console.error('Error stopping job:', error);
      throw error;
    }
  };

  const resumeJob = async (jobId) => {
    try {
      await axios.post(`${API_BASE_URL}/status/${jobId}/resume`);
      await fetchJobs();
    } catch (error) {
      console.error('Error resuming job:', error);
      throw error;
    }
  };

  const getConfiguration = async () => {
    try {
      const response = await axios.get(`${API_BASE_URL}/configuration`);
      return response.data;
    } catch (error) {
      console.error('Error getting configuration:', error);
      throw error;
    }
  };

  const updateConfiguration = async (config) => {
    try {
      await axios.put(`${API_BASE_URL}/configuration`, config);
    } catch (error) {
      console.error('Error updating configuration:', error);
      throw error;
    }
  };

  return (
    <JobContext.Provider value={{
      jobs,
      connection,
      fetchJobs,
      submitJob,
      getJobStatus,
      startJob,
      stopJob,
      resumeJob,
      getConfiguration,
      updateConfiguration
    }}>
      {children}
    </JobContext.Provider>
  );
};

export const useJobs = () => useContext(JobContext);
