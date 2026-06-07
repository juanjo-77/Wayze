import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { events } from '../services/api';

export default function CreateEventPage() {
  const navigate = useNavigate();
  const [form, setForm] = useState({
    title: '',
    description: '',
    eventDate: '',
    location: '',
    latitude: '',
    longitude: '',
    notifyBefore: true,
    notifyMinutesBefore: 30,
  });

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      await events.create({
        ...form,
        latitude: form.latitude ? parseFloat(form.latitude) : null,
        longitude: form.longitude ? parseFloat(form.longitude) : null,
        eventDate: new Date(form.eventDate).toISOString(),
      });
      navigate('/');
    } catch {
      alert('Error al crear evento');
    }
  };

  return (
    <div style={styles.container}>
      <div style={styles.header}>
        <button style={styles.backBtn} onClick={() => navigate('/')}>
          ← Volver
        </button>
        <h1 style={styles.title}>Nuevo Evento</h1>
      </div>

      <form onSubmit={handleSubmit} style={styles.form}>
        <input
          style={styles.input}
          placeholder="Título del evento"
          value={form.title}
          onChange={(e) => setForm({ ...form, title: e.target.value })}
          required
        />

        <textarea
          style={styles.textarea}
          placeholder="Descripción (opcional)"
          value={form.description}
          onChange={(e) => setForm({ ...form, description: e.target.value })}
        />

        <label style={styles.label}>Fecha y hora</label>
        <input
          style={styles.input}
          type="datetime-local"
          value={form.eventDate}
          onChange={(e) => setForm({ ...form, eventDate: e.target.value })}
          required
        />

        <input
          style={styles.input}
          placeholder="Dirección (opcional)"
          value={form.location}
          onChange={(e) => setForm({ ...form, location: e.target.value })}
        />

        <div style={styles.row}>
          <input
            style={{ ...styles.input, flex: 1 }}
            placeholder="Latitud"
            type="number"
            step="any"
            value={form.latitude}
            onChange={(e) => setForm({ ...form, latitude: e.target.value })}
          />
          <input
            style={{ ...styles.input, flex: 1 }}
            placeholder="Longitud"
            type="number"
            step="any"
            value={form.longitude}
            onChange={(e) => setForm({ ...form, longitude: e.target.value })}
          />
        </div>

        <label style={styles.checkbox}>
          <input
            type="checkbox"
            checked={form.notifyBefore}
            onChange={(e) => setForm({ ...form, notifyBefore: e.target.checked })}
          />
          Notificarme antes
        </label>

        {form.notifyBefore && (
          <select
            style={styles.input}
            value={form.notifyMinutesBefore}
            onChange={(e) => setForm({ ...form, notifyMinutesBefore: parseInt(e.target.value) })}
          >
            <option value={15}>15 minutos antes</option>
            <option value={30}>30 minutos antes</option>
            <option value={60}>1 hora antes</option>
            <option value={1440}>1 día antes</option>
          </select>
        )}

        <button style={styles.submitBtn} type="submit">
          Guardar Evento
        </button>
      </form>
    </div>
  );
}

const styles = {
  container: {
    minHeight: '100vh',
    background: '#f5f6fa',
    padding: '20px',
  },
  header: {
    display: 'flex',
    alignItems: 'center',
    gap: '15px',
    marginBottom: '30px',
  },
  backBtn: {
    padding: '10px 20px',
    borderRadius: '10px',
    border: 'none',
    background: '#3498db',
    color: 'white',
    cursor: 'pointer',
    fontSize: '14px',
  },
  title: { fontSize: '1.5rem', color: '#2c3e50', margin: 0 },
  form: {
    display: 'flex',
    flexDirection: 'column',
    gap: '15px',
  },
  label: {
    color: '#2c3e50',
    fontWeight: 'bold',
    marginBottom: '-5px',
  },
  input: {
    padding: '14px',
    borderRadius: '12px',
    border: '2px solid #e0e0e0',
    fontSize: '16px',
    outline: 'none',
  },
  textarea: {
    padding: '14px',
    borderRadius: '12px',
    border: '2px solid #e0e0e0',
    fontSize: '16px',
    outline: 'none',
    minHeight: '80px',
    resize: 'vertical',
  },
  row: {
    display: 'flex',
    gap: '10px',
  },
  checkbox: {
    display: 'flex',
    alignItems: 'center',
    gap: '10px',
    color: '#2c3e50',
    fontSize: '16px',
  },
  submitBtn: {
    padding: '16px',
    borderRadius: '12px',
    border: 'none',
    background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)',
    color: 'white',
    fontSize: '18px',
    fontWeight: 'bold',
    cursor: 'pointer',
    marginTop: '10px',
  },
};
