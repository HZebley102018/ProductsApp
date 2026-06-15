// js/formHandler.js

//This fiunction will bind the form submission event to the form in the modal
function bindFormSubmission() {
    //When a form is sibmitted the following event will be triggered
    $(document).on('submit', 'form', function (e) {
        //override the default form submission behavior
        e.preventDefault();
        alert("Form submit is being handled by AJAX instead of default form submission.");
        var form = $(this);
        $.ajax({
            //call the HomeController's UpdateProduct action method
            url: '/Home/UpdateProductFromModal',
            type: 'POST',
            //transform the input fiels in the form to a serialized string
            data: form.serialize(),
            success: function (response) {
                alert(response);

                //response is the HTML content of the updated product card
                var productId = form.find('input[name="Id"]').val();
                //find the product card with the matching data-id attribute and replace with the updated card
                $('div[data-id="' + productId + '"].card').replaceWith(response);

                //hide the modal
                var modal = bootstrap.Modal.getInstance(document.getElementById('editProductModal'));
                modal.hide();
            },
            error: function () {
                console.error('An error occurred while submitting the form');
            }
        });
    });
}