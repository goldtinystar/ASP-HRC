import View from "./post-list.html"

function Controller() {
    const $ctrl = this;
};

export default {
    templateUrl: View,
    bindings: {
        posts: "<"
    },
    controller: Controller
};