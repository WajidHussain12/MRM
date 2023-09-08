
    $(document).ready(function () {
        function info_modal(msg) {
            $('#msgModal .modal-header').css({ "background-color": "#3c94c7", "border-bottom": "none" });
            $('#msgModal .modal-footer').css({ "border-top": "none" });
            $('#msgModal .modal_btn').css({ "background-color": "#3c94c7" });
            $('#msgModal .modal-title').html("Info..!");
            $('#msgModal .modal-body').html("<img src='/Content/Images/info.png' class = 'icon_img' /><span style='margin-left:15px' class='info'>" + msg + "</span>").css({ "color": "#3c94c7" });
            $('#msgModal').modal();
        }

        function success_modal(msg) {
            $('#msgModal .modal-header').css({ "background-color": "#17B186", "border-bottom": "none" });
            $('#msgModal .modal-footer').css({ "border-top": "none" });
            $('#msgModal .modal_btn').css({ "background-color": "#17B186" });
            $('#msgModal .modal-title').html("Done..!");
            $('#msgModal .modal-body').html("<img src='/Content/Images/success.png' class = 'icon_img' /><span style='margin-left:15px' class='success'>" + msg + "</span>").css({ "color": "#17B186" });
            $('#msgModal').modal();
        }


        function error_modal(msg) {
            $('#msgModal .modal-header').css({ "background-color": "#ff6b6b", "border-bottom": "none" });
            $('#msgModal .modal-footer').css({ "border-top": "none" });
            $('#msgModal .modal_btn').css({ "background-color": "#ff6b6b" });
            $('#msgModal .modal-title').html("Error..!");
            $('#msgModal .modal-body').html("<img src='/Content/Images/error.png' class = 'icon_img' /><span class='error_img'>" + msg + "</span>");
            $('#msgModal').modal();
        }

    });
