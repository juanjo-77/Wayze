import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { events, weather } from '../services/api';

export default function MapPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [event, setEvent] = useState(null);
  const [weatherData, setWeatherData] = useState(null);

  useEffect(() => {
    loadEvent();
  }, [id]);

  const loadEvent = async () => {
    try {
      const { data } = await events.getById(id);
      setEvent(data);

      if (data.latitude && data.longitude) {
        const { data: w } = await weather.get(data.latitude, data.longitude);
        setWeatherData(w);

        loadMap(data.latitude, data.longitude, data.location);
      }
    } catch {
      navigate('/');
    }
  };

  const loadMap = (lat, lon, location) => {
    const mapDiv = document.getElementById('map');
    if (!mapDiv) return;

    const mapUrl = `https://maps.google.com/maps?q=${lat},${lon}&z=15&output=embed`;
    mapDiv.innerHTML = `
      <iframe
        src="${mapUrl}"
        style="width:100%;height:100%;border:0;border-radius:16px;"
        allowfullscreen
        loading="lazy"
      ></iframe>
    `;
  };

  const openInWaze = () => {
    if (!event?.latitude || !event?.longitude) return;
    window.open(
      `https://waze.com/ul?ll=${event.latitude},${event.longitude}&navigate=yes`,
      '_blank'
    );
  };

  const openInGoogleMaps = () => {
    if (!event?.latitude || !event?.longitude) return;
    window.open(
      `https://maps.google.com/maps?daddr=${event.latitude},${event.longitude}`,
      '_blank'
    );
  };

  if (!event) return <div style={styles.loading}>Cargando...</div>;

  const getSuggestion = () => {
    if (!weatherData) return null;
    const desc = weatherData.description?.toLowerCase() || '';
    if (desc.includes('lluvia') || desc.includes('tormenta')) {
      return '🌧 Está lloviendo. ¡No olvides llevar sombrilla!';
    }
    if (desc.includes('nieve')) {
      return '❄️ Está nevando. ¡Abrígate bien!';
    }
    if (weatherData.temperature > 30) {
      return '☀️ Hace mucho calor. ¡Lleva agua!';
    }
    if (desc.includes('nube')) {
      return '☁️ Día nublado. Lleva chaqueta por si acaso.';
    }
    return null;
  };

  return (
    <div style={styles.container}>
      <div style={styles.header}>
        <button style={styles.backBtn} onClick={() => navigate('/')}>
          ← Volver
        </button>
        <h1 style={styles.title}>{event.title}</h1>
      </div>

      <div id="map" style={styles.map}>
        <p style={{ textAlign: 'center', color: '#999', padding: '50px' }}>
          Cargando mapa...
        </p>
      </div>

      {event.location && (
        <p style={styles.location}>📍 {event.location}</p>
      )}

      {weatherData && (
        <div style={styles.weatherCard}>
          <h3 style={styles.weatherTitle}>
            Clima en {weatherData.city || 'la ubicación'}
          </h3>
          <p style={styles.weatherInfo}>
            {weatherData.description} - {weatherData.temperature}°C
          </p>
          {getSuggestion() && (
            <p style={styles.suggestion}>{getSuggestion()}</p>
          )}
        </div>
      )}

      <div style={styles.actions}>
        <button style={styles.wazeBtn} onClick={openInWaze}>
          🚗 Abrir en Waze
        </button>
        <button style={styles.mapsBtn} onClick={openInGoogleMaps}>
          🗺 Abrir en Google Maps
        </button>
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
  loading: {
    minHeight: '100vh',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'center',
    color: '#999',
    fontSize: '1.2rem',
  },
  header: {
    display: 'flex',
    alignItems: 'center',
    gap: '15px',
    marginBottom: '20px',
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
  title: { fontSize: '1.4rem', color: '#2c3e50', margin: 0, flex: 1 },
  map: {
    height: '300px',
    borderRadius: '16px',
    overflow: 'hidden',
    marginBottom: '20px',
    background: '#e0e0e0',
  },
  location: {
    color: '#3498db',
    fontSize: '1.1rem',
    marginBottom: '20px',
  },
  weatherCard: {
    background: 'white',
    borderRadius: '16px',
    padding: '20px',
    boxShadow: '0 2px 10px rgba(0,0,0,0.08)',
    marginBottom: '20px',
  },
  weatherTitle: { margin: '0 0 10px 0', color: '#2c3e50' },
  weatherInfo: { color: '#555', margin: '0 0 10px 0' },
  suggestion: {
    background: '#fff3cd',
    color: '#856404',
    padding: '12px',
    borderRadius: '10px',
    margin: 0,
    fontWeight: 'bold',
  },
  actions: {
    display: 'flex',
    flexDirection: 'column',
    gap: '12px',
  },
  wazeBtn: {
    padding: '16px',
    borderRadius: '12px',
    border: 'none',
    background: '#33ccff',
    color: 'white',
    fontSize: '18px',
    fontWeight: 'bold',
    cursor: 'pointer',
  },
  mapsBtn: {
    padding: '16px',
    borderRadius: '12px',
    border: 'none',
    background: '#4285F4',
    color: 'white',
    fontSize: '18px',
    fontWeight: 'bold',
    cursor: 'pointer',
  },
};
