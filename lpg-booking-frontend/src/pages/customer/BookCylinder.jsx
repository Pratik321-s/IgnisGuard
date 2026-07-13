import { useEffect, useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import customerService from '../../services/customerService';
import bookingService from '../../services/bookingService';
import paymentService from '../../services/paymentService';

const BookCylinder = () => {
  const navigate = useNavigate();

  const [profile, setProfile] = useState(null);
  const [pageLoading, setPageLoading] = useState(true);

  const [cylinderCount] = useState(1);
  
  const [bookingDetails, setBookingDetails] = useState(null);
  const [showPaymentModal, setShowPaymentModal] = useState(false);
  const [cardNumber, setCardNumber] = useState('');
  const [cardExpiry, setCardExpiry] = useState('');
  const [cardCvv, setCardCvv] = useState('');

  const [errors, setErrors] = useState({});
  const [touched, setTouched] = useState({});
  const [loading, setLoading] = useState(false);
  const [paymentLoading, setPaymentLoading] = useState(false);
  const [errorMsg, setErrorMsg] = useState('');
  const [successMsg, setSuccessMsg] = useState('');
  const [canBook, setCanBook] = useState(true);

  const CylinderPrice = 950.00;

  useEffect(() => {
    const checkProfileAndHistory = async () => {
      try {
        const data = await customerService.getProfile();
        setProfile(data);
        if (data.status === 'Suspended') {
          setErrorMsg("Your gas connection has been suspended. Cylinder booking is disabled.");
          setCanBook(false);
          setPageLoading(false);
          return;
        }

        const history = await bookingService.getHistory();
        const nonCancelled = history.filter(b => b.status !== 'Cancelled');
        if (nonCancelled.length > 0) {
          const lastBooking = nonCancelled[0];
          const lastBookingDate = new Date(lastBooking.bookingDate);
          const currentDate = new Date();
          const diffTime = Math.abs(currentDate - lastBookingDate);
          const diffDays = diffTime / (1000 * 60 * 60 * 24);
          
          if (diffDays < 25) {
            const remainingDays = Math.ceil(25 - diffDays);
            setErrorMsg(`Minimum gap between refills is 25 days. You can book another cylinder in ${remainingDays} day(s).`);
            setCanBook(false);
          }
        }
      } catch (err) {
        console.error("Failed to load profile/history", err);
        if (err.response && err.response.status === 404) {
          setErrorMsg("Please complete your connection profile before booking a cylinder.");
        } else {
          setErrorMsg("Failed to retrieve connection settings. Try again later.");
        }
      } finally {
        setPageLoading(false);
      }
    };
    checkProfileAndHistory();
  }, []);

  const validateCard = (name, value) => {
    let error = '';
    if (name === 'cardNumber') {
      if (!value) {
        error = 'Card number is required.';
      } else if (!/^\d{16}$/.test(value.replace(/\s+/g, ''))) {
        error = 'Please enter a valid 16-digit credit card number.';
      }
    } else if (name === 'cardExpiry') {
      if (!value) {
        error = 'Expiry date is required.';
      } else {
        const match = value.match(/^(0[1-9]|1[0-2])\/?([0-9]{2})$/);
        if (!match) {
          error = 'Expiry date must be in MM/YY format.';
        } else {
          const month = parseInt(match[1], 10);
          const year = parseInt(match[2], 10);
          
          const currentDate = new Date();
          const currentMonth = currentDate.getMonth() + 1;
          const currentYear = currentDate.getFullYear() % 100;
          
          if (year < currentYear || (year === currentYear && month < currentMonth)) {
            error = 'Expiry date must be in the future.';
          }
        }
      }
    } else if (name === 'cardCvv') {
      if (!value) {
        error = 'CVV is required.';
      } else if (!/^\d{3}$/.test(value)) {
        error = 'CVV must be exactly 3 digits.';
      }
    }
    return error;
  };

  const handleCardBlur = (e) => {
    const { name, value } = e.target;
    setTouched({ ...touched, [name]: true });
    const err = validateCard(name, value);
    setErrors(prev => ({ ...prev, [name]: err }));
  };

  const handleCardChange = (e) => {
    const { name, value } = e.target;
    if (name === 'cardNumber') setCardNumber(value.replace(/\D/g, '').substring(0, 16));
    if (name === 'cardExpiry') {
      let val = value.replace(/\D/g, '');
      if (val.length >= 2) {
        val = val.substring(0, 2) + '/' + val.substring(2, 4);
      }
      setCardExpiry(val.substring(0, 5));
    }
    if (name === 'cardCvv') setCardCvv(value.replace(/\D/g, '').substring(0, 3));

    if (touched[name]) {
      const err = validateCard(name, value);
      setErrors(prev => ({ ...prev, [name]: err }));
    }
  };

  const handleBookingSubmit = async (e) => {
    e.preventDefault();
    setErrorMsg('');
    setLoading(true);

    try {
      const booking = await bookingService.createBooking(cylinderCount);
      setBookingDetails(booking);
      setShowPaymentModal(true);
      setCardNumber('');
      setCardExpiry('');
      setCardCvv('');
      setTouched({});
      setErrors({});
    } catch (err) {
      console.error(err);
      setErrorMsg(err.response?.data?.message || 'Cylinder booking failed.');
    } finally {
      setLoading(false);
    }
  };

  const handlePaymentSubmit = async (e) => {
    e.preventDefault();
    setErrorMsg('');

    const newTouched = { cardNumber: true, cardExpiry: true, cardCvv: true };
    setTouched(newTouched);

    const cardErr = validateCard('cardNumber', cardNumber);
    const expErr = validateCard('cardExpiry', cardExpiry);
    const cvvErr = validateCard('cardCvv', cardCvv);

    if (cardErr || expErr || cvvErr) {
      setErrors({ cardNumber: cardErr, cardExpiry: expErr, cardCvv: cvvErr });
      return;
    }

    setPaymentLoading(true);
    try {
      await paymentService.verifyPayment(
        bookingDetails.id,
        bookingDetails.razorpayOrderId,
        `pay_sim_${Math.random().toString(36).substring(2, 10).toUpperCase()}`,
        `sig_sim_${Math.random().toString(36).substring(2, 12).toUpperCase()}`
      );
      
      setSuccessMsg(`Payment completed! Booking ID: #${bookingDetails.id} is confirmed.`);
      setShowPaymentModal(false);
      
      setTimeout(() => {
        navigate('/customer/dashboard');
      }, 2000);
    } catch (err) {
      console.error(err);
      setErrorMsg(err.response?.data?.message || 'Payment verification failed.');
    } finally {
      setPaymentLoading(false);
    }
  };

  if (pageLoading) {
    return (
      <div className="d-flex justify-content-center py-5">
        <div className="spinner-border text-orange" role="status" style={{ color: '#ff5e36' }}>
          <span className="visually-hidden">Loading...</span>
        </div>
      </div>
    );
  }

  const isSuspended = profile && profile.status === 'Suspended';
  const hasNoProfile = !profile;

  return (
    <div className="container py-4 d-flex justify-content-center align-items-center animate-slide-up">
      <div className="glass-panel p-4 p-md-5 w-100" style={{ maxWidth: '580px' }}>
        <h2 className="text-white mb-1">Book Refill Cylinder</h2>
        <p className="text-secondary small border-bottom border-secondary-subtle pb-3 mb-4">Request a new LPG delivery to your service address</p>

        {errorMsg && (
          <div className="alert alert-danger d-flex align-items-center gap-2 border-danger-subtle bg-danger bg-opacity-10 text-danger rounded-3 small p-3 mb-4">
            <i className="bi bi-exclamation-triangle-fill fs-5"></i>
            <div>{errorMsg}</div>
          </div>
        )}

        {successMsg && (
          <div className="alert alert-success d-flex align-items-center gap-2 border-success-subtle bg-success bg-opacity-10 text-success rounded-3 small p-3 mb-4">
            <i className="bi bi-check-circle-fill fs-5"></i>
            <div>{successMsg}</div>
          </div>
        )}

        {hasNoProfile ? (
          <div className="text-center py-4">
            <p className="text-secondary small mb-3">You must complete your connection profile settings first.</p>
            <Link to="/customer/complete-profile" className="btn btn-gradient-primary rounded-pill px-4">
              Complete Profile Setup
            </Link>
          </div>
        ) : isSuspended ? (
          <div className="text-center py-4">
            <p className="text-secondary small">Your account connection is suspended. Booking refills is prohibited.</p>
            <Link to="/customer/dashboard" className="btn btn-outline-light rounded-pill px-4 mt-3">
              Go to Dashboard
            </Link>
          </div>
        ) : (
          <form onSubmit={handleBookingSubmit}>
            {/* Distributor Details read-only */}
            <div className="glass-card p-3 mb-4">
              <span className="text-secondary small d-block">Distributor Agency</span>
              <span className="text-white fw-semibold fs-5">{profile.preferredDistributorName}</span>
              <span className="text-secondary small d-block mt-2">Delivery Address</span>
              <span className="text-white-50 small">{profile.address}, {profile.city}, {profile.state} - {profile.pinCode}</span>
            </div>

            {/* Cylinder Count */}
            <div className="mb-4">
              <label className="form-label form-label-custom" htmlFor="cylinderCount">Cylinder Refills Count</label>
              <div className="d-flex align-items-center gap-3">
                <span className="fs-3 fw-bold text-white px-2">1</span>
                <span className="text-muted small ms-auto">(Exactly 1 cylinder per booking policy)</span>
              </div>
            </div>

            {/* Cost Details */}
            <div className="border-top border-secondary-subtle pt-3 mb-4">
              <div className="d-flex justify-content-between mb-2">
                <span className="text-secondary">Refill Price (x{cylinderCount})</span>
                <span className="text-white">₹ {(CylinderPrice * cylinderCount).toFixed(2)}</span>
              </div>
              <div className="d-flex justify-content-between mb-2">
                <span className="text-secondary">GST & Delivery Charges</span>
                <span className="text-success small fw-semibold">FREE</span>
              </div>
              <hr className="border-secondary-subtle" />
              <div className="d-flex justify-content-between">
                <span className="text-white fw-bold">Total Amount Due</span>
                <span className="text-orange fw-bold fs-4" style={{ color: '#ff5e36' }}>₹ {(CylinderPrice * cylinderCount).toFixed(2)}</span>
              </div>
            </div>

            {/* Submit Button */}
            <button
              type="submit"
              className="btn btn-gradient-primary w-100 rounded-pill py-2.5 display-font fs-5 d-flex align-items-center justify-content-center gap-2"
              disabled={loading || !canBook}
            >
              {loading ? (
                <span className="spinner-border spinner-border-sm" role="status"></span>
              ) : (
                <>
                  <i className="bi bi-cart-check-fill"></i> Proceed to Checkout
                </>
              )}
            </button>
          </form>
        )}
      </div>

      {/* Payment Gateway Mock Modal */}
      {showPaymentModal && bookingDetails && (
        <div className="modal show d-block" tabIndex="-1" style={{ backgroundColor: 'rgba(11, 15, 25, 0.85)', backdropFilter: 'blur(8px)' }}>
          <div className="modal-dialog modal-dialog-centered" style={{ maxWidth: '460px' }}>
            <div className="modal-content glass-panel p-4 border border-secondary border-opacity-30">
              <div className="modal-header border-0 pb-0">
                 <h5 className="modal-title text-white d-flex align-items-center gap-2">
                  <i className="bi bi-shield-fill-check text-success"></i> Razorpay Sandbox Checkout
                </h5>
                <button type="button" className="btn-close" onClick={() => setShowPaymentModal(false)} disabled={paymentLoading}></button>
              </div>
              
              <div className="modal-body text-secondary small py-4">
                <p>Simulated secure checkout for Order: <span className="text-white fw-semibold">{bookingDetails.razorpayOrderId}</span></p>
                <div className="d-flex justify-content-between mb-4 bg-secondary p-3 rounded-3" style={{ backgroundColor: 'rgba(255,255,255,0.02)' }}>
                  <span>Amount to Charge:</span>
                  <span className="text-orange fw-bold" style={{ color: '#ff5e36' }}>₹ {bookingDetails.totalAmount}</span>
                </div>

                <form onSubmit={handlePaymentSubmit}>
                  {/* Card Number */}
                  <div className="mb-3">
                    <label className="form-label form-label-custom" htmlFor="cardNumber">16-Digit Card Number</label>
                    <input
                      id="cardNumber"
                      name="cardNumber"
                      type="text"
                      className={`form-control form-control-custom ${touched.cardNumber && errors.cardNumber ? 'is-invalid-custom' : ''}`}
                      placeholder="4111 2222 3333 4444"
                      value={cardNumber}
                      onChange={handleCardChange}
                      onBlur={handleCardBlur}
                      disabled={paymentLoading}
                    />
                    {touched.cardNumber && errors.cardNumber && (
                      <div className="invalid-feedback-custom">{errors.cardNumber}</div>
                    )}
                  </div>

                  {/* Expiry & CVV */}
                  <div className="row g-3 mb-4">
                    <div className="col-6">
                      <label className="form-label form-label-custom" htmlFor="cardExpiry">Expiry Date</label>
                      <input
                        id="cardExpiry"
                        name="cardExpiry"
                        type="text"
                        className={`form-control form-control-custom ${touched.cardExpiry && errors.cardExpiry ? 'is-invalid-custom' : ''}`}
                        placeholder="MM/YY"
                        value={cardExpiry}
                        onChange={handleCardChange}
                        onBlur={handleCardBlur}
                        disabled={paymentLoading}
                      />
                      {touched.cardExpiry && errors.cardExpiry && (
                        <div className="invalid-feedback-custom">{errors.cardExpiry}</div>
                      )}
                    </div>
                    <div className="col-6">
                      <label className="form-label form-label-custom" htmlFor="cardCvv">CVV Code</label>
                      <input
                        id="cardCvv"
                        name="cardCvv"
                        type="password"
                        className={`form-control form-control-custom ${touched.cardCvv && errors.cardCvv ? 'is-invalid-custom' : ''}`}
                        placeholder="123"
                        value={cardCvv}
                        onChange={handleCardChange}
                        onBlur={handleCardBlur}
                        disabled={paymentLoading}
                      />
                      {touched.cardCvv && errors.cardCvv && (
                        <div className="invalid-feedback-custom">{errors.cardCvv}</div>
                      )}
                    </div>
                  </div>

                  <button
                    type="submit"
                    className="btn btn-success w-100 rounded-pill py-2.5 fw-semibold d-flex align-items-center justify-content-center gap-2"
                    disabled={paymentLoading}
                  >
                    {paymentLoading ? (
                      <span className="spinner-border spinner-border-sm" role="status"></span>
                    ) : (
                      <>
                        <i className="bi bi-wallet2"></i> Authorize Mock Payment
                      </>
                    )}
                  </button>
                </form>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default BookCylinder;
