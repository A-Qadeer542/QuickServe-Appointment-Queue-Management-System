import { useState } from 'react';
import { createService } from '../api/services';

const initialForm = {
  name: '',
  durationMinutes: 30,
  businessId: 1,
};

function CreateService() {
  const [form, setForm] = useState(initialForm);
  const [submitting, setSubmitting] = useState(false);
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');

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
      await createService({
        name: form.name.trim(),
        durationMinutes: Number(form.durationMinutes),
        businessId: Number(form.businessId),
      });
      setMessage('Service created');
      setForm(initialForm);
    } catch (err) {
      setError(err.response?.data?.error ?? 'Unable to create service');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <p className="eyebrow">Services</p>
          <h1 className="title">Create Service</h1>
        </div>
      </div>
      <form className="form" onSubmit={handleSubmit}>
        <div className="form-grid">
          <label className="form-field">
            <span>Name</span>
            <input
              name="name"
              value={form.name}
              onChange={handleChange}
              placeholder="Service name"
              required
              maxLength={100}
            />
          </label>
          <label className="form-field">
            <span>Duration (minutes)</span>
            <input
              name="durationMinutes"
              type="number"
              min={1}
              max={480}
              value={form.durationMinutes}
              onChange={handleChange}
              required
            />
          </label>
          <label className="form-field">
            <span>Business ID</span>
            <input
              name="businessId"
              type="number"
              min={1}
              value={form.businessId}
              onChange={handleChange}
              required
            />
          </label>
        </div>
        <div className="actions">
          <button type="submit" disabled={submitting}>
            {submitting ? 'Saving...' : 'Save Service'}
          </button>
        </div>
        {message && <p className="success">{message}</p>}
        {error && <p className="error">{error}</p>}
      </form>
    </div>
  );
}

export default CreateService;

