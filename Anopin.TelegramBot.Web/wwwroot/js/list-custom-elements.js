let customElementsLengthIndexes = [];

function createCustomElement(parent, customElement) {

    // Создаем основной контейнер
    const index = getNextIndex();
    const container = document.createElement("div");
    container.classList.add("d-flex", "align-items-center", "w-100", "mb-3");

    const idHidden = document.createElement("input");
    idHidden.type = "hidden";
    idHidden.name = `Input.CustomElements[${index}].CustomElementId`;
    idHidden.id = `Input_CustomElements_${index}__CustomElementId`
    idHidden.value = customElement.id;
    container.appendChild(idHidden);

    const descriptionHidden = document.createElement("input");
    descriptionHidden.type = "hidden";
    descriptionHidden.name = `Input.CustomElements[${index}].ValueDescription`;
    descriptionHidden.id = `Input_CustomElements_${index}__ValueDescription`
    descriptionHidden.value = customElement.valueDescription;
    container.appendChild(descriptionHidden);


    // Создаем первый input для ключа
    const keyDiv = document.createElement("div");
    keyDiv.classList.add("me-3", "flex-fill");

    const keyLabel = document.createElement("label");
    keyLabel.setAttribute("for", `Input_CustomElements_${index}__KeyText`);
    keyLabel.classList.add("form-label");
    keyLabel.textContent = "Текст кнопки";

    const keyInput = document.createElement("input");
    keyInput.type = "text";
    keyInput.classList.add("form-control");
    keyInput.id = `Input_CustomElements_${index}__KeyText`;
    keyInput.name = `Input.CustomElements[${index}].KeyText`;
    keyInput.setAttribute("data-val", "true");
    keyInput.setAttribute("data-val-required", "Текст для кнопки обязательное поле.");
    keyInput.placeholder = customElement.keyName;

    const spanKey = document.createElement("span");
    spanKey.classList.add("text-danger", "field-validation-valid");
    spanKey.setAttribute("data-valmsg-for", `Input.CustomElements[${index}].KeyText`)
    spanKey.setAttribute("data-valmsg-replace", "true")

    keyDiv.appendChild(keyLabel);
    keyDiv.appendChild(keyInput);
    keyDiv.appendChild(spanKey);

    // Создаем второй input для значения с подсказкой
    const valueDiv = document.createElement("div");
    valueDiv.classList.add("me-3", "position-relative", "flex-fill");

    const valueLabel = document.createElement("label");
    valueLabel.setAttribute("for", `Input_CustomElements_${index}__ValueText`);
    valueLabel.classList.add("form-label");
    valueLabel.textContent = "Значение в кнопке";

    // Добавляем подсказку, если она есть
    if (customElement.valueDescription != null) {
        const tooltipSpan = document.createElement("span");
        tooltipSpan.classList.add("ms-1");
        tooltipSpan.setAttribute("data-bs-toggle", "tooltip");
        tooltipSpan.setAttribute("data-bs-placement", "top");
        tooltipSpan.setAttribute("title", customElement.valueDescription);

        const tooltipIcon = document.createElement("i");
        tooltipIcon.classList.add("bi", "bi-question-circle", "text-muted");
        tooltipSpan.appendChild(tooltipIcon);
        valueLabel.appendChild(tooltipSpan);
    }


    const valueInput = document.createElement("input");
    valueInput.type = "text";
    valueInput.classList.add("form-control");
    valueInput.setAttribute("data-val", "true");
    valueInput.setAttribute("data-val-required", "Значение для кнопки обязательное поле.");

    valueInput.id = `Input_CustomElements_${index}__ValueText`;
    valueInput.name = `Input.CustomElements[${index}].ValueText`;
    valueInput.placeholder = customElement.valueName;

    const spanValue = document.createElement("span")
    spanValue.classList.add("text-danger", "field-validation-valid");
    spanValue.setAttribute("data-valmsg-for", `Input.CustomElements[${index}].ValueText`)
    spanValue.setAttribute("data-valmsg-replace", "true")

    valueDiv.appendChild(valueLabel);
    valueDiv.appendChild(valueInput);
    valueDiv.appendChild(spanValue);

    // Создаем кнопку удаления
    const deleteButton = document.createElement("button");
    deleteButton.type = "button";
    deleteButton.classList.add("btn", "btn-danger");
    deleteButton.setAttribute("aria-label", "Удалить элемент");

    const deleteIcon = document.createElement("i");
    deleteIcon.classList.add("bi", "bi-x-lg");
    deleteButton.appendChild(deleteIcon);

    deleteButton.onclick = () => {
        removeContainer(container, index);
    }
    // Собираем все элементы в контейнер
    container.appendChild(keyDiv);
    container.appendChild(valueDiv);
    container.appendChild(deleteButton);

    // Вставляем созданный элемент в DOM
    parent.appendChild(container);

    // Инициализируем tooltip
    updateTooltips(container);
}

function getNextIndex() {
    const length = customElementsLengthIndexes.length;
    if (length === 0) {
        customElementsLengthIndexes.push(0);
        return 0;
    }

    const nextIndex = customElementsLengthIndexes[length - 1] + 1;
    customElementsLengthIndexes.push(nextIndex);
    return nextIndex;
}

function removeIndex(index) {

    const elem = customElementsLengthIndexes.indexOf(index);
    if (elem > -1) {
        customElementsLengthIndexes.splice(elem, 1);
    }
}

function removeContainer(container, index) {
    var removeHidden = document.createElement("input");
    removeHidden.type = "hidden";
    removeHidden.name = `Input.CustomElements[${index}].Removed`;
    removeHidden.value = "true";

    container.appendChild(removeHidden);
    container.classList.add("d-none");
    removeIndex(index);
}

function updateCustoms(parent) {
    const children = Array.from(parent.children);

    children.forEach((elem, inx) => {
        customElementsLengthIndexes.push(inx);

        const button = elem.querySelector("button");
        console.log(button);

        button.onclick = () => {
            removeContainer(elem, inx);
        }

        updateTooltips(elem);
    });

}

function updateTooltips(container) {
    const tooltipTriggerList = Array.from(container.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.forEach(function (tooltipTriggerEl) {
        new bootstrap.Tooltip(tooltipTriggerEl);
    });
}

