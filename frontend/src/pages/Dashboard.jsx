import { useEffect, useState } from 'react';
import { fetchTodayAppointments } from '../api/appointments';

const statusLabel = {
  0: 'Booked',
  1: 'In Progress',
  2: 'Completed',
};

const statusTone = {
  0: 'status booked',
  1: 'status in-progress',
  2: 'status completed',
};

function Dashboard() {
  const [appointments, setAppointments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const load = async () => {
      setLoading(true);
      setError('');
      try {
        const data = await fetchTodayAppointments();
        setAppointments(data);
      } catch (err) {
        setError(err.response?.data?.error ?? 'Unable to load appointments');
      } finally {
        setLoading(false);
      }
    };

    load();
  }, []);

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <p className="eyebrow">Dashboard</p>
          <h1 className="title">Today&apos;s Appointments</h1>
        </div>
      </div>
      {loading && <p className="muted">Loading appointments...</p>}
      {!loading && error && <p className="error">{error}</p>}
      {!loading && !error && appointments.length === 0 && (
        <p className="muted">No appointments scheduled for today.</p>
      )}
      {!loading && !error && appointments.length > 0 && (
        <div className="table">
          <div className="table-head">
            <span>Customer</span>
            <span>Service</span>
            <span>Time</span>
            <span>Status</span>
          </div>
          {appointments.map((appointment) => (
            <div key={appointment.id} className="table-row">
              <span className="cell-strong">{appointment.customerName}</span>
              <span>{appointment.serviceName}</span>
              <span>{new Date(appointment.appointmentTime).toLocaleString()}</span>
              <span className={statusTone[appointment.status] ?? 'status booked'}>
                {statusLabel[appointment.status] ?? 'Booked'}
              </span>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

export default Dashboard;

