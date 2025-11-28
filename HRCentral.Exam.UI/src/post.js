import View from "./post.html"

function Controller($http, $route) {
    const $ctrl = this;

    $ctrl.newComment = {
        author: "",
        body: "",
        attachment: null
    }

    $ctrl.$onInit = function () {
        if ($ctrl.post && $ctrl.post.comments) {
            $ctrl.post.comments.forEach(function (comment) {
                if (comment.createdAt) {
                    if (typeof comment.createdAt === 'string') {
                        let dateString = comment.createdAt;
                        if (!dateString.endsWith('Z') && !dateString.includes('+') && !dateString.match(/[+-]\d{2}:\d{2}$/)) {
                            dateString = dateString + 'Z';
                        }
                        comment.createdAt = new Date(dateString);
                    }
                }
            });
        }
    };

    $ctrl.onAttachmentChange = function (event) {
        var file = event.target.files && event.target.files.length > 0 ? event.target.files[0] : null;
        $ctrl.newComment.attachment = file;
    };

    $ctrl.create = function () {
        const formData = new FormData();
        formData.append("Author", $ctrl.newComment.author || "");
        formData.append("Body", $ctrl.newComment.body || "");

        var fileInput = document.getElementById('attachment');
        var file = null;
        if (fileInput && fileInput.files && fileInput.files.length > 0) {
            file = fileInput.files[0];
        }

        if (file) {
            formData.append("Attachment", file, file.name);
        }


        return $http.post("~/Post/" + $ctrl.post.id + "/comment", formData, {
            transformRequest: angular.identity,
            headers: { "Content-Type": undefined }
        }).then(function (response) {
            console.log('Comment submitted successfully:', response);

            $ctrl.newComment = {
                author: "",
                body: "",
                attachment: null
            };
            var fileInput = document.querySelector('input[type="file"]');
            if (fileInput) fileInput.value = '';
            $route.reload();
        }).catch(function (error) {
            alert('Failed to submit comment: ' + (error.data?.message || error.statusText || 'Unknown error'));
        });
    };
};

export default {
    templateUrl: View,
    bindings: {
        post: "<"
    },
    controller: ['$http', '$route', Controller]
};