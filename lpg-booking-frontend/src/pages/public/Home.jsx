import { Link } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';

const Home = () => {
  const { user } = useAuth();

  return (
    <div className="container py-5 my-md-5 animate-slide-up">
      {/* Hero Section */}
      <div className="glass-panel p-5 text-center mb-5 position-relative overflow-hidden" style={{ border: '1px solid var(--border-color)', backgroundColor: 'var(--bg-secondary)' }}>
        <div className="position-relative" style={{ zIndex: 1 }}>
          <i className="bi bi-fire display-1 d-block mb-3 animate-fade-in" style={{ color: 'var(--primary-color)', filter: 'drop-shadow(0 4px 8px rgba(255,95,37,0.25))' }}></i>
          <h1 className="display-3 fw-black mb-1" style={{ letterSpacing: '-0.04em', color: 'var(--text-primary)' }}>
            Ignis<span style={{ background: 'var(--primary-gradient)', WebkitBackgroundClip: 'text', WebkitTextFillColor: 'transparent' }}>Guard</span>
          </h1>
          <p className="text-orange fw-semibold fs-5 mb-4" style={{ color: '#ff5e36', letterSpacing: '0.05em' }}>
            Protecting Every LPG Delivery
          </p>
          <p className="col-lg-8 mx-auto lead text-secondary mb-4" style={{ fontSize: '1.15rem', lineHeight: '1.75' }}>
            Experience the ultimate, secure, and hassle-free LPG cylinder booking and distribution management ecosystem. Order cylinders, track delivery status in real-time, and manage stock inventory with precision.
          </p>
          <div className="d-grid gap-3 d-sm-flex justify-content-sm-center">
            {user ? (
              <Link to={`/${user.role.toLowerCase()}/dashboard`} className="btn btn-gradient-primary btn-lg px-5 rounded-pill display-font">
                Go to Dashboard
              </Link>
            ) : (
              <>
                <Link to="/login" className="btn btn-gradient-primary btn-lg px-5 rounded-pill display-font">
                  Login to Account
                </Link>
                <Link 
                  to="/register" 
                  className="btn btn-lg px-5 rounded-pill display-font" 
                  style={{ 
                    border: '1px solid var(--border-color)', 
                    color: 'var(--text-primary)', 
                    background: 'var(--bg-secondary)',
                    transition: 'all 0.3s cubic-bezier(0.16, 1, 0.3, 1)' 
                  }}
                  onMouseEnter={(e) => {
                    e.currentTarget.style.borderColor = 'var(--border-focus)';
                    e.currentTarget.style.backgroundColor = 'var(--bg-primary)';
                  }}
                  onMouseLeave={(e) => {
                    e.currentTarget.style.borderColor = 'var(--border-color)';
                    e.currentTarget.style.backgroundColor = 'var(--bg-secondary)';
                  }}
                >
                  Register User
                </Link>
              </>
            )}
          </div>
        </div>
      </div>

      {/* Feature Cards Grid */}
      <div className="row g-4 justify-content-center text-center">
        <div className="col-md-4">
          <div className="glass-card p-4 h-100">
            <div className="d-inline-flex align-items-center justify-content-center rounded-circle p-3 mb-3" style={{ color: 'var(--primary-color)', backgroundColor: 'rgba(255, 95, 37, 0.08)', width: '60px', height: '60px' }}>
              <i className="bi bi-clock-history fs-3"></i>
            </div>
            <h3 className="fs-5 mb-2 fw-bold" style={{ color: 'var(--text-primary)' }}>Instant Booking</h3>
            <p className="small mb-0" style={{ color: 'var(--text-secondary)' }}>Place cylinder delivery requests in seconds with pre-saved connection profiles and preferred dealers.</p>
          </div>
        </div>
        <div className="col-md-4">
          <div className="glass-card p-4 h-100">
            <div className="d-inline-flex align-items-center justify-content-center rounded-circle p-3 mb-3" style={{ color: '#ca8a04', backgroundColor: 'rgba(202, 138, 4, 0.08)', width: '60px', height: '60px' }}>
              <i className="bi bi-shield-fill-check fs-3"></i>
            </div>
            <h3 className="fs-5 mb-2 fw-bold" style={{ color: 'var(--text-primary)' }}>Secure Payments</h3>
            <p className="small mb-0" style={{ color: 'var(--text-secondary)' }}>Processed through standard Razorpay APIs with full transaction checksum signature validation.</p>
          </div>
        </div>
        <div className="col-md-4">
          <div className="glass-card p-4 h-100">
            <div className="d-inline-flex align-items-center justify-content-center rounded-circle p-3 mb-3" style={{ color: '#ea580c', backgroundColor: 'rgba(234, 88, 12, 0.08)', width: '60px', height: '60px' }}>
              <i className="bi bi-geo-alt-fill fs-3"></i>
            </div>
            <h3 className="fs-5 mb-2 fw-bold" style={{ color: 'var(--text-primary)' }}>Real-time Tracking</h3>
            <p className="small mb-0" style={{ color: 'var(--text-secondary)' }}>Monitor the lifecycle of your booking as distributors assign delivery agents to bring cylinders directly to your door.</p>
          </div>
        </div>
      </div>
    </div>

  );
};

export default Home;
