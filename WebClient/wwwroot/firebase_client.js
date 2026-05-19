import { initializeApp } from "https://www.gstatic.com/firebasejs/10.12.1/firebase-app.js";
import { getMessaging, getToken, onMessage } from "https://www.gstatic.com/firebasejs/10.12.1/firebase-messaging.js";
// Web app's Firebase configuration
// Should be copied during project initialization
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

const app = initializeApp(firebaseConfig);
const messaging = getMessaging(app);
// URL to your site webhook for saving an user token.
const webhook_url = '';
const tokenSentLocalTitle = 'tokenSentToServer';

// Handle incoming messages. Called when:
// - a message is received while the app has focus
// - the user clicks on an app notification created by a service worker `messaging.onBackgroundMessage` handler.
onMessage(messaging, (payload) => {
    // In case if need to show notification even for current focused tab of your page
    navigator.serviceWorker.getRegistration('/firebase-cloud-messaging-push-scope').then(registration => {
        registration.showNotification(
            payload.notification.title, {
            body: payload.notification.body,
        });
    });

    // TODO Update UI if necessary to show the received message.
});

// Check if browser supports push-notifications
if (
    !('Notification' in window &&
        'serviceWorker' in navigator &&
        'localStorage' in window &&
        'fetch' in window &&
        'postMessage' in window)
) {
    if (!('Notification' in window)) {
        console.error('Notification not supported');
    } else if (!('serviceWorker' in navigator)) {
        console.error('ServiceWorker not supported');
    } else if (!('localStorage' in window)) {
        console.error('LocalStorage not supported');
    } else if (!('fetch' in window)) {
        console.error('fetch not supported');
    } else if (!('postMessage' in window)) {
        console.error('postMessage not supported');
    }

    console.warn('This browser does not support push-notifications.');
    console.log('Is HTTPS', window.location.protocol === 'https:');
    console.log('Support Notification', 'Notification' in window);
    console.log('Support ServiceWorker', 'serviceWorker' in navigator);
    console.log('Support LocalStorage', 'localStorage' in window);
    console.log('Support fetch', 'fetch' in window);
    console.log('Support postMessage', 'postMessage' in window);
} else {
    console.log(Notification.permission);
    if (Notification.permission === 'granted') {
        getUserToken();
    } else {
        requestPermission();
    }
}

// Request user permission for push-notifications
function requestPermission() {
    console.log('Requesting permission...');
    Notification.requestPermission().then((permission) => {
        if (permission === 'granted') {
            console.log('Notification permission granted.');
            getUserToken();
        } else {
            console.log('Unable to get permission to notify.');
        }
    });
}

// Get user registration token
function getUserToken() {
    // Register a service worker to use script with github pages. As firebase required to store serviceWorker only in the root.
    if ("serviceWorker" in navigator) {
        navigator.serviceWorker
            .register("/firebase-messaging-sw.js")
            .then(function (registration) {

                console.log("Registration successful, scope is:", registration.scope);
                // Get registration token. Initially this makes a network call, once retrieved
                // subsequent calls to getToken will return from cache.
                degetToken(messaging, {
                    vapidKey: 'BAZhlo_b1bcgxgUeHl0PVswltYL7iE2ne9Xr_4geNFuQnvu-jyiLsuuRSeAejOzsxrvVwolobDTbjnV1eWUR1sA',
                    serviceWorkerRegistration: registration
                }).then((currentToken) => {
                    if (currentToken) {

                        var navigator_info = window.navigator;
                        var screen_info = window.screen;
                        var uid = navigator_info.mimeTypes.length;
                        uid += navigator_info.userAgent.replace(/\D+/g, '');
                        uid += navigator_info.plugins.length;
                        uid += screen_info.height || '';
                        uid += screen_info.width || '';
                        uid += screen_info.pixelDepth || '';
                        window.localStorage.setItem('my-deviceid', uid);
                        window.localStorage.setItem('firebase-token', currentToken);
                        //fetch("https://api-dev.hpte.vn/api/user/create-firebase-token", {
                        fetch("https://api-qldh.benhvien199.vn/api/user/create-firebase-token", {
                            headers: {
                                "Authentication": 'Bearer ' + localStorage.getItem("my-access-token"),
                                "Content-Type": "application/json",
                                "Accept": "application/json",
                            },
                            method: "POST",
                            body: JSON.stringify({
                                AccessToken: localStorage.getItem("my-access-token"),
                                LoginProvider: "Website",
                                FireBaseToken: currentToken,
                                DeviceId: uid
                            })
                        }).then(function (res) {
                            console.log(res);
                            return res;
                        }).then(function (data) { console.log(JSON.stringify(data)) });


                    } else {
                        // Show permission request.
                        console.log('No registration token available. Request permission to generate one.');

                        setTokenSentToServer(false);
                    }
                }).catch((err) => {
                    console.log('An error occurred while retrieving token. ', err);
                    setTokenSentToServer(false);
                });
            })
            .catch(function (err) {
                console.log("Service worker registration failed, error:", err);
            });
    }
}

// Send the registration token your application server, so that it can:
// - send messages back to this app
// - subscribe/unsubscribe the token from topics
function sendTokenToServer(currentToken) {
    console.log(currentToken);
    if (!isTokenSentToServer()) {
        console.log('Sending token to server...');


        var navigator_info = window.navigator;
        var screen_info = window.screen;
        var uid = navigator_info.mimeTypes.length;
        uid += navigator_info.userAgent.replace(/\D+/g, '');
        uid += navigator_info.plugins.length;
        uid += screen_info.height || '';
        uid += screen_info.width || '';
        uid += screen_info.pixelDepth || '';
        window.localStorage.setItem('my-deviceid', uid);
        window.localStorage.setItem('firebase-token', currentToken);
        //fetch("https://api-dev.hpte.vn/api/user/create-firebase-token", {
        fetch("https://api-qldh.benhvien199.vn/api/user/create-firebase-token", {
            headers: {
                "Authentication": 'Bearer ' + localStorage.getItem("my-access-token"),
                "Content-Type": "application/json",
                "Accept": "application/json",
            },
            method: "POST",
            body: JSON.stringify({
                AccessToken: localStorage.getItem("my-access-token"),
                LoginProvider: "Website",
                FireBaseToken: currentToken,
                DeviceId: uid
            })
        }).then(function (res) {
            console.log(res);
            return res;
        }).then(function (data) { console.log(JSON.stringify(data)) });


        //setTokenSentToServer(true);
        //if (webhook_url) {
        //    // TODO: Send the current token to your server.
        //    $.post(webhook_url, { token: currentToken }, function () {
        //        console.log('Token sent to the server...');
        //    });
        //}

    } else {
        console.log('Token already sent to server so won\'t send it again unless it changes');
    }
}

// Update local information about token been sent to the server
function setTokenSentToServer(sent) {
    window.localStorage.setItem(tokenSentLocalTitle, sent ? '1' : '0');
}

// Check local information if token was sent to server
function isTokenSentToServer() {
    return window.localStorage.getItem(tokenSentLocalTitle) === '1';
}