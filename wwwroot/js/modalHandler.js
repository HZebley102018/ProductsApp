// js/modalHandler.js

function bindEditProductEvent(taxRate) {
    //every edit button has a class of edit-product. When clicked, it will trigger the following event
    $(document).on('click', '.edit-product', function (e) {
        e.preventDefault();

        //get product id from data-id attribute in html
        var productId = $(this).data('id');
        alert("You clicked the edit button for product with ID: " + productId);
        $.ajax({
            //call the showUpdateModal action method in HomeController
            url: '/Home/ShowUpdateProductForm',
            data: { id: productId },
            success: function (result) {
                alert(result);

                //result is the HTML content of the modal returned by the ShowUpdateModal action method. We will insert this HTML into the modal's body and then display the modal.

                //replace the modal content with the result
                $('#editProductModal .modal-content').html(result);

                //make sure the image url is set to the current image
                var currentImage = $('div[data-id="' + productId + '"] img').attr('src');
                currentImage = currentImage.replace("/images/", "").trim();
                $("#ImageUrl").val(currentImage);

                //use Bootsrap's modal method to show the modal
                var modal = new bootstrap.Modal(document.getElementById('editProductModal'));
                modal.show();

                //Initialize dynamically loaded form
                initializeForm(taxRate);
            },
            error: function () {
                console.error('An error occurred while loading the form');
            }
        });
    });
}