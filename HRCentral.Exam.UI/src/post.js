import View from "./post.html"

function Controller($http, $route) {
    const $ctrl = this;

    $ctrl.newComment = {
        author: "",
        body: ""
    }

    $ctrl.create = function () {
        $http.post("~/post/" + $ctrl.post.id + "/comment", $ctrl.newComment).then(function () {
            $route.reload();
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