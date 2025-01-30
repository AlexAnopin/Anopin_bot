// Для взаимодействия с заголовочным чекбоксом
const selectAllCheckbox = document.getElementById('select-all-checkbox');
selectAllCheckbox.addEventListener('change', function () {
    const checkboxes = document.querySelectorAll('input[type="checkbox"][id$="User_Checked"]');
    checkboxes.forEach(cb => cb.checked = selectAllCheckbox.checked);
});


async function loadUsers() {

    const response = await fetch(`/api/user`);
    const users = await response.json();
    if (users === undefined)
        return;

    const table = document.getElementById("user-table");
    const tableBody = table.lastElementChild;

    const progressContainer = document.getElementById("loading-overlay");
    const progressBar = progressContainer.firstElementChild;


    const usersList = Array.from({length: users.length}, (_, i) => ({
        id: users[i].id,
        username: users[i].username,
        firstname: users[i].firstname,
        lastname: users[i].lastname,
        checked: isUserChecked(users[i].id)
    }));

    const len = users.length;
    progressContainer.style.display = "flex";
    const fragment = document.createDocumentFragment();
    users.forEach((user, i) => {
        const row = document.createElement("tr");
        row.innerHTML = `
        <td><input type="hidden" name="Model.Input.Users[${i}].UserId" value="${usersList[i].id}"/> </td>
        <td><input type="checkbox" name="Model.Input.Users[${i}].IsChecked" id="${i}_User_Checked" value="${usersList[i].checked}"/> </td>
        <td>${strOrEmpty(usersList[i].username)}</td>
        <td>${strOrEmpty(usersList[i].firstname)}</td>
        <td>${strOrEmpty(usersList[i].lastname)}</td>`;
        fragment.appendChild(row);

        let progress = (i / len) * 100;
        progressBar.setAttribute("aria-valuenow", progress.toString());
        progressBar.style.width = progress + "%";
    });

    tableBody.appendChild(fragment);
    progressContainer.style.display = "none";
}

function isUserChecked(id) {
    const model = getUsers();
    if (model === undefined) return false;

    var filtered = model.filter(data => data.userId === id)[0];
    if (filtered === undefined) return false;

    return filtered.isChecked;
}

function strOrEmpty(str) {
    if (str === undefined || str === null)
        return "";

    return str;
}