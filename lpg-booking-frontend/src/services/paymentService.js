import api from './api';

const paymentService = {
  verifyPayment: async (bookingId, razorpayOrderId, razorpayPaymentId, razorpaySignature) => {
    const response = await api.post('/payment/verify', {
      bookingId,
      razorpayOrderId,
      razorpayPaymentId,
      razorpaySignature,
    });
    return response.data;
  },
};

export default paymentService;
