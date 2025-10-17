document.addEventListener("DOMContentLoaded", function() {

    // ---------- Check if user is logged in ----------
    const loggedInUser = JSON.parse(localStorage.getItem('loggedInUser'));
    const paymentSection = document.getElementById('payment');

    if(!loggedInUser){
        alert('You must login to book a parking slot!');
        window.location.href = "login.html";
    }

    // ---------- Demo Payment Form ----------
    const paymentForm = document.getElementById('paymentForm');
    const paymentMessage = document.getElementById('paymentMessage');

    if(paymentForm){
        paymentForm.addEventListener('submit', function(e){
            e.preventDefault();

            const slot = document.getElementById('slot').value;
            const card = document.getElementById('card').value.trim();
            const amount = document.getElementById('amount').value;

            if(!slot || !card){
                paymentMessage.innerHTML = '<div class="alert alert-danger">Please fill all fields.</div>';
                return;
            }

            // Save booking for logged-in user
            let bookings = JSON.parse(localStorage.getItem('bookings')) || [];
            bookings.push({
                username: loggedInUser.username,
                slot: slot,
                amount: amount,
                date: new Date().toLocaleString()
            });
            localStorage.setItem('bookings', JSON.stringify(bookings));

            paymentMessage.innerHTML = `<div class="alert alert-success">
                Payment successful!<br>
                Slot <strong>${slot}</strong> booked by <strong>${loggedInUser.username}</strong>.<br>
                Amount Paid: ₹${amount}
            </div>`;
            paymentForm.reset();
        });
    }

});