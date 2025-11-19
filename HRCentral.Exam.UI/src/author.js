import View from "./author.html"

function Controller($http, $route) {
    const $ctrl = this;

    $ctrl.author = $route.current.params.name;

    console.log("comments", $ctrl.comments);
};

export default {
    templateUrl: View,
    bindings: {
        comments: "<"
    },
    controller: ['$http', '$route', Controller]
};