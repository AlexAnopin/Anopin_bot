let selectedUserId = null;

// Загрузка данных при загрузке страницы
$(document).ready(function () {
    updateCustoms(document.getElementById("customElements"));
    loadUsers().then(r => console.log('users loaded.'));
});


// Нажатие на кнопку создания кастомного элемента
async function onElementCreated(id) {
    const response = await fetch(`/api/notification/custom/${id}`);
    const customElement = await response.json();

    const parent = document.getElementById("customElements");
    createCustomElement(parent, customElement);
}

// Поиск по имени пользователю
async function fetchUsers() {
    const query = document.getElementById('userInput').value;
    const userList = document.getElementById('userList');
    userList.innerHTML = '';

    if (query.length === 0) return;

    const response = await fetch(`/api/user/search?query=${query}&admin=true`);
    const users = await response.json();
    if (users === undefined) return;

    users.forEach(user => {
        const li = document.createElement('li');
        li.textContent = user.username;
        li.classList.add('list-group-item');
        li.onclick = () => selectUserFromModal(user.id, user.username);
        userList.appendChild(li);
    });
}

/// Выбор пользователя в модальном окне
function selectUserFromModal(userId, userName) {
    selectedUserId = userId;
    document.getElementById('userInput').value = userName;
    document.getElementById('userList').innerHTML = ''; // Очистка списка
    const warningAlert = document.getElementById("warning-modal-alert");
    warningAlert.classList.add("d-none");
}

/// Отправка тестового сообщения
async function sendNotification() {

    const warningAlert = document.getElementById("warning-modal-alert");
    warningAlert.classList.add("d-none");

    if (!selectedUserId) {
        warningAlert.classList.remove("d-none");
        warningAlert.textContent = "Сначала выбери пользователя";
        return;
    }


    const form = document.getElementById('form-notification');
    const validate = $(form).valid();
    if (!validate) {
        warningAlert.classList.remove("d-none");
        warningAlert.textContent = "Сначала нужно заполнить форму";
        return;
    }

    const formData = new FormData(form);
    const loading = document.getElementById("loading-modal");
    loading.classList.remove("d-none");


    console.log(formData);
    
    const obj = {
        "users": [],
    };

    formData.forEach(function (value, key) {
        if (key.endsWith("IsChecked")) {
            let userIndex = key.match(/\d/)[0];
            let userId = formData[`Model.Input.Users[${userIndex}].UserId`]
            console.log(`key = ${key}, user = ${userId}, value = ${value}`);

            obj["users"].push(userId);
        } else if (key.startsWith("Input")) {
            obj[key] = value;
        }
    });

    console.log(obj)

    const response = await fetch(`/api/notification/send/test/${selectedUserId}`, {
        method: 'POST',
        body: formData,
    });

    loading.classList.add("d-none");
    console.log(response);
    if (response.ok || response.body === 4) {
        alert("Уведомление отправлено!");
        $('#notificationModal').modal('hide');
        selectedUserId = null;
        document.getElementById('userInput').value = "";
    } else {
        alert("Ошибка при отправке уведомления. Отправь лог из консоли.");
    }
}