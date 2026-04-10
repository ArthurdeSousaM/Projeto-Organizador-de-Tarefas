window.storageGet = (key) => {
    return localStorage.getItem(key);
};

window.storageSet = (key, value) => {
    localStorage.setItem(key, value);
};

window.storageRemove = (key) => {
    localStorage.removeItem(key);
};
