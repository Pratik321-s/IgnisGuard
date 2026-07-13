import Navbar from './Navbar';
import Sidebar from './Sidebar';
import { useAuth } from '../../context/AuthContext';

const LayoutWrapper = ({ children }) => {
  const { user } = useAuth();

  return (
    <div className="d-flex flex-column min-vh-100" style={{ backgroundColor: 'var(--bg-primary)' }}>
      <Navbar />

      <div className="flex-grow-1 container-fluid p-0 d-flex">
        {user ? (
          <div className="row g-0 w-100">
            {/* Sidebar Column */}
            <aside className="col-12 col-lg-2 position-fixed vh-100 border-end" style={{ backgroundColor: 'var(--bg-secondary)', borderColor: 'var(--border-color)' }}>
              <Sidebar />
            </aside>
            {/* Main Content Column */}
            <main className="col-12 col-lg-10 ms-auto p-4 p-md-5 overflow-auto animate-fade-in" style={{ backgroundColor: 'var(--bg-primary)' }}>
              <div className="container-xxl p-0">
                {children}
              </div>
            </main>
          </div>
        ) : (
          <main className="flex-grow-1 d-flex flex-column justify-content-center p-4 animate-fade-in" style={{ backgroundColor: 'var(--bg-primary)' }}>
            <div className="w-100">
              {children}
            </div>
          </main>
        )}
      </div>
    </div>
  );
};

export default LayoutWrapper;
