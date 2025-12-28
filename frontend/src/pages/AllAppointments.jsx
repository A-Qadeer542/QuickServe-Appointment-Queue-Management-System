import { useEffect, useState } from 'react';
import { fetchAllAppointments } from '../api/appointments';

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

function AllAppointments() {
  const [appointments, setAppointments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const load = async () => {
      setLoading(true);
      setError('');
      try {
        const data = await fetchAllAppointments();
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
          <p className="eyebrow">Appointments</p>
          <h1 className="title">All Appointments</h1>
        </div>
      </div>
      {loading && <p className="muted">Loading appointments...</p>}
      {!loading && error && <p className="error">{error}</p>}
      {!loading && !error && appointments.length === 0 && (
        <p className="muted">No appointments found.</p>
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

export default AllAppointments;

