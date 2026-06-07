import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { events } from '../services/api';

export default function CalendarPage() {
  const [eventList, setEventList] = useState([]);
  const navigate = useNavigate();

  useEffect(() => {
    loadEvents();
  }, []);

  const loadEvents = async () => {
    try {
      const { data } = await events.getAll();
      setEventList(data.events);
    } catch {
      navigate('/login');
    }
  };

  const handleDelete = async (id) => {
    if (window.confirm('¿Eliminar este evento?')) {
      await events.delete(id);
      loadEvents();
    }
  };

  const handleComplete = async (id) => {
    await events.complete(id);
    loadEvents();
  };

  const getWeatherIcon = (weather) => {
    if (!weather) return '☀️';
    if (weather.includes('lluvia')) return '🌧';
    if (weather.includes('nube')) return '☁️';
    return '☀️';
  };

  return (
    <div style={styles.container}>
      <div style={styles.header}>
        <h1 style={styles.title}>📅 Mis Eventos</h1>
        <button style={styles.addBtn} onClick={() => navigate('/create')}>
          + Nuevo
        </button>
      </div>

      <div style={styles.list}>
        {eventList.length === 0 && (
          <p style={styles.empty}>No tienes eventos. ¡Crea uno!</p>
        )}
        {eventList.map((evt) => (
          <div
            key={evt.id}
            style={{
              ...styles.card,
              opacity: evt.completed ? 0.5 : 1,
            }}
          >
            <div style={styles.cardHeader}>
              <h3 style={styles.cardTitle}>{evt.title}</h3>
              {evt.completed && <span style={styles.badge}>✅ Hecho</span>}
            </div>
            <p style={styles.date}>
              {new Date(evt.eventDate).toLocaleDateString('es-ES', {
                weekday: 'long',
                year: 'numeric',
                month: 'long',
                day: 'numeric',
                hour: '2-digit',
                minute: '2-digit',
              })}
            </p>
            {evt.location && (
              <p style={styles.location}>📍 {evt.location}</p>
            )}
            {evt.weather && (
              <p style={styles.weather}>
                {getWeatherIcon(evt.weather)} {evt.weather}
              </p>
            )}
            {evt.description && (
              <p style={styles.description}>{evt.description}</p>
            )}
            <div style={styles.actions}>
              <button
                style={styles.mapBtn}
                onClick={() => navigate(`/map/${evt.id}`)}
              >
                🗺 Mapa
              </button>
              {!evt.completed && (
                <button
                  style={styles.doneBtn}
                  onClick={() => handleComplete(evt.id)}
                >
                  ✅ Completar
                </button>
              )}
              <button
                style={styles.deleteBtn}
                onClick={() => handleDelete(evt.id)}
              >
                🗑
              </button>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

const styles = {
  container: {
    minHeight: '100vh',
    background: '#f5f6fa',
    padding: '20px',
    paddingBottom: '100px',
  },
  header: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: '20px',
  },
  title: { fontSize: '1.8rem', color: '#2c3e50', margin: 0 },
  addBtn: {
    padding: '12px 24px',
    borderRadius: '12px',
    border: 'none',
    background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)',
    color: 'white',
    fontSize: '16px',
    fontWeight: 'bold',
    cursor: 'pointer',
  },
  list: { display: 'flex', flexDirection: 'column', gap: '15px' },
  empty: { textAlign: 'center', color: '#999', marginTop: '50px', fontSize: '1.1rem' },
  card: {
    background: 'white',
    borderRadius: '16px',
    padding: '20px',
    boxShadow: '0 2px 10px rgba(0,0,0,0.08)',
  },
  cardHeader: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: '8px',
  },
  cardTitle: { margin: 0, fontSize: '1.2rem', color: '#2c3e50' },
  badge: {
    background: '#27ae60',
    color: 'white',
    padding: '4px 10px',
    borderRadius: '20px',
    fontSize: '0.8rem',
  },
  date: { color: '#7f8c8d', fontSize: '0.9rem', margin: '5px 0' },
  location: { color: '#3498db', margin: '5px 0' },
  weather: { color: '#e67e22', margin: '5px 0' },
  description: { color: '#555', margin: '5px 0' },
  actions: {
    display: 'flex',
    gap: '10px',
    marginTop: '15px',
  },
  mapBtn: {
    padding: '8px 16px',
    borderRadius: '8px',
    border: 'none',
    background: '#3498db',
    color: 'white',
    cursor: 'pointer',
    flex: 1,
  },
  doneBtn: {
    padding: '8px 16px',
    borderRadius: '8px',
    border: 'none',
    background: '#27ae60',
    color: 'white',
    cursor: 'pointer',
    flex: 1,
  },
  deleteBtn: {
    padding: '8px 12px',
    borderRadius: '8px',
    border: 'none',
    background: '#e74c3c',
    color: 'white',
    cursor: 'pointer',
  },
};
