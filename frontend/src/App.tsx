import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom'
import Dashboard from './pages/Dashboard'
import Customers from './pages/Customers'
import Payments from './pages/Payments'
import Locations from './pages/Locations'
import WorkspaceTypes from './pages/WorkspaceTypes'
import Workspaces from './pages/Workspaces'
import Reservations from './pages/Reservations'
import './styles/index.css'
import './styles/App.css'

function App() {
  return (
    <Router>
      <div className="app">
        <main className="main-content">
          <Routes>
            <Route path="/" element={<Navigate to="/dashboard" replace />} />
            <Route path="/dashboard" element={<Dashboard />} />
            <Route path="/customers" element={<Customers />} />
            <Route path="/payments" element={<Payments />} />
            <Route path="/locations" element={<Locations />} />
            <Route path="/workspace-types" element={<WorkspaceTypes />} />
            <Route path="/workspaces" element={<Workspaces />} />
            <Route path="/reservations" element={<Reservations />} />
            <Route path="*" element={<Navigate to="/dashboard" replace />} />
          </Routes>
        </main>
      </div>
    </Router>
  )
}

export default App