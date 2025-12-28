import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import Navigation from './components/Navigation';
import Dashboard from './pages/Dashboard';
import CreateService from './pages/CreateService';
import BookAppointment from './pages/BookAppointment';
import AllAppointments from './pages/AllAppointments';
import './App.css';

function App() {
  return (
    <BrowserRouter>
      <div className="app">
        <Navigation />
        <main className="content">
          <Routes>
            <Route path="/" element={<Navigate to="/dashboard" replace />} />
            <Route path="/dashboard" element={<Dashboard />} />
            <Route path="/appointments" element={<AllAppointments />} />
            <Route path="/services/new" element={<CreateService />} />
            <Route path="/appointments/new" element={<BookAppointment />} />
          </Routes>
        </main>
      </div>
    </BrowserRouter>
  );
}

export default App;
