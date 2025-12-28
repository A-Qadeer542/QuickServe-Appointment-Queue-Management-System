import { useEffect, useState } from 'react';
import { createAppointment } from '../api/appointments';
import { fetchServices } from '../api/services';

const initialForm = {
  customerName: '',
  serviceName: '',
  appointmentTime: '',
};

function BookAppointment() {
  const [services, setServices] = useState([]);
  const [form, setForm] = useState(initialForm);
  const [loadingServices, setLoadingServices] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');

  useEffect(() => {
    const loadServices = async () => {
      setLoadingServices(true);
      setError('');
      try {
        const data = await fetchServices();
        setServices(data);
        setForm((current) => ({
          ...current,
          serviceName: data[0]?.name ?? '',
        }));
      } catch (err) {
        setError(err.response?.data?.error ?? 'Unable to load services');
      } finally {
        setLoadingServices(false);
      }
    };

    loadServices();
  }, []);

  const handleChange = (event) => {
    const { name, value } = event.target;
    setForm((current) => ({ ...current, [name]: value }));
  };

  const handleSubmit = async (event) => {
    event.preventDefault();
    setSubmitting(true);
    setMessage('');
    setError('');
    try {
      await createAppointment({
        customerName: form.customerName.trim(),
        serviceName: form.serviceName,
        appointmentTime: new Date(form.appointmentTime).toISOString(),
      });
      setMessage('Appointment booked');
      setForm((current) => ({
        ...initialForm,
        serviceName: current.serviceName,
      }));
    } catch (err) {
      setError(err.response?.data?.error ?? 'Unable to book appointment');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <p className="eyebrow">Appointments</p>
          <h1 className="title">Book Appointment</h1>
        </div>
      </div>
      <form className="form" onSubmit={handleSubmit}>
        <div className="form-grid">
          <label className="form-field">
            <span>Customer name</span>
            <input
              name="customerName"
              value={form.customerName}
              onChange={handleChange}
              placeholder="Customer name"
              required
              maxLength={100}
            />
          </label>
          <label className="form-field">
            <span>Service</span>
            <select
              name="serviceName"
              value={form.serviceName}
              onChange={handleChange}
              disabled={loadingServices || services.length === 0}
              required
            >
              {services.map((service) => (
                <option key={service.id} value={service.name}>
                  {service.name}
                </option>
              ))}
            </select>
          </label>
          <label className="form-field">
            <span>Appointment time</span>
            <input
              name="appointmentTime"
              type="datetime-local"
              value={form.appointmentTime}
              onChange={handleChange}
              required
            />
          </label>
        </div>
        <div className="actions">
          <button type="submit" disabled={submitting || services.length === 0}>
            {submitting ? 'Booking...' : 'Book Appointment'}
          </button>
        </div>
        {message && <p className="success">{message}</p>}
        {error && <p className="error">{error}</p>}
        {!error && !loadingServices && services.length === 0 && (
          <p className="muted">Create a service first to book an appointment.</p>
        )}
      </form>
    </div>
  );
}

export default BookAppointment;

