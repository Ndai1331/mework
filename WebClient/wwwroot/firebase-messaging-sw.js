

// Give the ServiceWorker access to Firebase Messaging.
// In version 9 it uses modules, so to simplify will use a 'compat' version for the ServiceWorker.
importScripts('https://www.gstatic.com/firebasejs/9.11.0/firebase-app-compat.js');
importScripts('https://www.gstatic.com/firebasejs/9.11.0/firebase-messaging-compat.js');

// Web app's Firebase configuration
const firebaseConfig = {
    apiKey: "AIzaSyD-73kMOynIpoiW6rkU1KA226pWKeHg_-E",
    authDomain: "hospital-d8ced.firebaseapp.com",
    databaseURL: "https://hospital-d8ced-default-rtdb.asia-southeast1.firebasedatabase.app",
    projectId: "hospital-d8ced",
    storageBucket: "hospital-d8ced.appspot.com",
    messagingSenderId: "80732226122",
    appId: "1:80732226122:web:dd2e103e8f32fd5925dcb3",
    measurementId: "G-NB9CLSTJZ8"

};

// Retrieve an instance of Firebase Messaging so that it can handle background messages.
firebase.initializeApp(firebaseConfig);
const messaging = firebase.messaging();

messaging.onBackgroundMessage(function (payload) {
    console.log('[firebase-messaging-sw.js] Received background message ', payload);

    var noti =  self.registration.showNotification(payload.notification.title, {
        body: payload.notification.body,
    });
    console.log(noti);
    return noti;
});

// Open/focus link in a notification message.
self.addEventListener('notificationclick', function (event) {
    const target = event.notification.data.click_action || '/';
    event.notification.close();

    event.waitUntil(clients.matchAll({
        type: 'window',
        includeUncontrolled: true
    }).then(function (clientList) {
        for (let i = 0; i < clientList.length; i++) {
            const client = clientList[i];
            if (client.url === target && 'focus' in client) {
                return client.focus();
            }
        }

        return clients.openWindow(target);
    }));
});