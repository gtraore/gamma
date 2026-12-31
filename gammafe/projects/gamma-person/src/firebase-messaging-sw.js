importScripts("https://www.gstatic.com/firebasejs/9.1.3/firebase-app-compat.js");
importScripts("https://www.gstatic.com/firebasejs/9.1.3/firebase-messaging-compat.js");

firebase.initializeApp({
  apiKey: "AIzaSyCkv4yZNF5ZKpCBgwG1y4LvBgNfSbWBKpw",
  authDomain: "gamma-fb.firebaseapp.com",
  databaseURL: "https://gamma-fb.firebaseio.com",
  projectId: "gamma-fb",
  storageBucket: "gamma-fb.appspot.com",
  messagingSenderId: "373734757136",
  appId: "1:373734757136:web:9e5f0ed6e828f869ea0b95",
  measurementId: "G-ZQ4VRVSSRE"
});

const messaging = firebase.messaging();
