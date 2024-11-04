/* list scripts */
$('.add').click(function () {

    $('.all').prop("checked", false);

    const items = $("#list-before input:checked:not('.all')");
    const n = items.length;
    if (n <= 0) {
        return;
    }
    items.each(function (idx, item) {
        changeState(item, true);
    });
});

$('.remove').click(function () {
    $('.all').prop("checked", false);
    const items = $("#list-after input:checked:not('.all')");

    items.each(function (idx, item) {
        changeState(item, false);
    });
});

function changeState(item, checked) {
    const choice = $(item);
    const appendTo = checked === true ? "#list-after" : "#list-before";
    choice.prop("checked", false);
    const container = choice.closest("a")[0];
    const inputChecked = container.querySelectorAll("input")[2];
    inputChecked.value = checked.toString();
    $(container).appendTo(appendTo);
}

/* toggle all checkboxes in group */
$('.all').click(function (e) {
    e.stopPropagation();
    const $this = $(this);
    if ($this.is(":checked")) {
        $this.parents('.list-group').find("[type=checkbox]").prop("checked", true);
    } else {
        $this.parents('.list-group').find("[type=checkbox]").prop("checked", false);
        $this.prop("checked", false);
    }
});

$('[type=checkbox]').click(function (e) {
    e.stopPropagation();
});

/* toggle checkbox when list group item is clicked */
$('.list-group a').click(selectUser);

function selectUser(e) {

    e.stopPropagation();

    const $this = $(this).find("[type=checkbox]");

    if ($this.is(":checked")) {
        $this.prop("checked", false);
    } else {
        $this.prop("checked", true);
    }

    if ($this.hasClass("all")) {
        $this.trigger('click');
    }
}