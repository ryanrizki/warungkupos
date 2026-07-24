// POS page: client-side cart, live calculation, validation, and payment POST.
(function () {
    "use strict";

    // Seeded to match the mockup (Total 11.000, Grand Total 9.650). Remove for a clean start.
    let items = [
        { itemName: "Indomie", quantity: 2, price: 2000 },
        { itemName: "Susu Kotak", quantity: 1, price: 7000 }
    ];

    const fmt = (n) => Number(n).toLocaleString("id-ID");

    function calc() {
        const total = items.reduce((s, i) => s + i.quantity * i.price, 0);
        const discountPercent = parseFloat($("#discountPercent").val()) || 0;
        const voucher = parseFloat($("#voucherAmount").val()) || 0;
        const discount = Math.round(total * discountPercent / 100);
        const grandTotal = total - discount - voucher;
        return { total, discount, voucher, grandTotal };
    }

    function renderItems() {
        const $body = $("#itemsBody").empty();
        items.forEach((i, idx) => {
            const subtotal = i.quantity * i.price;
            $body.append(
                `<tr>
                    <td>${$("<div>").text(i.itemName).html()}</td>
                    <td class="text-end">${i.quantity}</td>
                    <td class="text-end">${fmt(i.price)}</td>
                    <td class="text-end">${fmt(subtotal)}</td>
                    <td class="text-center"><button class="btn btn-sm btn-outline-dark" data-del="${idx}">Delete</button></td>
                </tr>`);
        });
        renderTotals();
    }

    function renderTotals() {
        const c = calc();
        $("#totalDisplay").text(fmt(c.total));
        $("#discountDisplay").text("-" + fmt(c.discount));
        $("#voucherDisplay").text("-" + fmt(c.voucher));
        $("#grandTotalDisplay").text(fmt(c.grandTotal));
    }

    // ---- Client-side validation for the "Add item" row ----
    function validateNewItem() {
        const name = $("#newItemName").val().trim();
        const qty = parseInt($("#newItemQty").val(), 10);
        const price = parseFloat($("#newItemPrice").val());
        const errors = [];
        if (!name) errors.push("Item name is required.");
        if (!Number.isInteger(qty) || qty < 1) errors.push("Quantity must be at least 1.");
        if (isNaN(price) || price < 0) errors.push("Price cannot be negative.");
        return { name, qty, price, errors };
    }

    $("#addItem").on("click", function () {
        const v = validateNewItem();
        if (v.errors.length) {
            $("#addItemError").text(v.errors.join(" "));
            return;
        }
        $("#addItemError").text("");
        items.push({ itemName: v.name, quantity: v.qty, price: v.price });
        $("#newItemName").val("");
        $("#newItemQty").val("");
        $("#newItemPrice").val("");
        renderItems();
    });

    $("#itemsBody").on("click", "[data-del]", function () {
        items.splice(parseInt($(this).data("del"), 10), 1);
        renderItems();
    });

    $("#discountPercent, #voucherAmount").on("input", renderTotals);

    // ---- Payment ----
    function validateBeforePay() {
        const errors = {};
        if (!$("#userLogin").val().trim()) errors.userLogin = "User login is required.";
        const d = parseFloat($("#discountPercent").val()) || 0;
        if (d < 0 || d > 100) errors.discountPercent = "Discount must be between 0 and 100.";
        const v = parseFloat($("#voucherAmount").val()) || 0;
        if (v < 0) errors.voucherAmount = "Voucher cannot be negative.";
        return errors;
    }

    function showFieldErrors(errors) {
        $("[data-error-for]").text("");
        Object.keys(errors).forEach((k) => $(`[data-error-for='${k}']`).text(errors[k]));
    }

    function pay(paymentType) {
        showFieldErrors({});
        if (items.length === 0) {
            alert("Add at least one item before payment.");
            return;
        }
        const errors = validateBeforePay();
        if (Object.keys(errors).length) {
            showFieldErrors(errors);
            return;
        }

        const payload = {
            userLogin: $("#userLogin").val().trim(),
            customerName: $("#customerName").val().trim(),
            discountPercent: parseFloat($("#discountPercent").val()) || 0,
            voucherAmount: parseFloat($("#voucherAmount").val()) || 0,
            paymentType: paymentType,
            items: items
        };

        $.ajax({
            url: "/Pos/Create",
            method: "POST",
            contentType: "application/json",
            headers: { "RequestVerificationToken": $("input[name='__RequestVerificationToken']").val() },
            data: JSON.stringify(payload)
        }).done(function (res) {
            alert(res.message);
            items = [];
            renderItems();
        }).fail(function (xhr) {
            const errs = (xhr.responseJSON && xhr.responseJSON.errors) || ["Failed to save transaction."];
            alert(errs.join("\n"));
        });
    }

    $("#payCash").on("click", () => pay("Cash"));
    $("#payNonCash").on("click", () => pay("Non Cash"));

    renderItems();
})();
