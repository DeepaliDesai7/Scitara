import { useState, useEffect } from 'react';
import './App.css';
import JobList from './components/JobList';
import JobSubmit from './components/JobSubmit';
import Configuration from './components/Configuration';
import { JobProvider } from './context/JobContext';

function App() {
  const [activeTab, setActiveTab] = useState('jobs');

  return (
    <JobProvider>
      <div className="app">
        <header className="app-header">
          <h1>Background Job Processor</h1>
          <nav className="nav-tabs">
            <button 
              className={activeTab === 'jobs' ? 'active' : ''} 
              onClick={() => setActiveTab('jobs')}
            >
              Jobs
            </button>
            <button 
              className={activeTab === 'submit' ? 'active' : ''} 
              onClick={() => setActiveTab('submit')}
            >
              Submit Job
            </button>
            <button 
              className={activeTab === 'config' ? 'active' : ''} 
              onClick={() => setActiveTab('config')}
            >
              Configuration
            </button>
          </nav>
        </header>
        <main className="app-main">
          {activeTab === 'jobs' && <JobList />}
          {activeTab === 'submit' && <JobSubmit />}
          {activeTab === 'config' && <Configuration />}
        </main>
      </div>
    </JobProvider>
  );
}

export default App;
