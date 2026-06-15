function updateComputedFields(taxRate) {
    var price = parseFloat($("#Price").val());
    if (!isNaN(price)) {

        var tax = price * taxRate;
        var formattedTax = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(tax);
        $("#FormattedEstimatedTax").val(formattedTax);
    }
}

//Only allow one of the image input fields to be filled in 
function toggleImageInput() {
    var imageFile = $("#ImageFile");
    var imageUrl = $("#ImageUrl");

    if (imageFile.val()) {
        imageUrl.prop("disabled", true);
        imageUrl.val("");
    }
    else {
        imageUrl.prop("disabled", false);
    }

    if (imageUrl.val()) {
        imageFile.prop("disabled", true);
        imageFile.val("");
    }
    else {
        imageFile.prop("disabled", false);
    }

}

//Bind Events for dynamically loaded content
function bindDynamicEvents(taxRate)
{
    $("#Price").on("input change", function () {
        updateComputedFields(taxRate);
    });
    $("#ImageFile, #ImageUrl").on("input change", toggleImageInput);
    
}

//Initialize fields and events
function initializeForm(taxRate)
{
    updateComputedFields(taxRate);
    toggleImageInput();
    bindDynamicEvents(taxRate);
}


