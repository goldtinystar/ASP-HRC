import View from "./post-list.html"

function Controller($location) {
    const $ctrl = this;

    const pageSize = 10;

    $ctrl.$onInit = function () {
        console.log("onInit");
        const p = parseInt($location.search().page || "0", 10);
        $ctrl.page = isNaN(p) ? 0 : p;
        $ctrl.hasMore = $ctrl.posts && $ctrl.posts.length === pageSize;
    };

    $ctrl.next = function () {
        if (!$ctrl.hasMore) return;
        $location.search("page", $ctrl.page + 1);
    };

    $ctrl.previous = function () {
        if ($ctrl.page === 0) return;
        $location.search("page", $ctrl.page - 1);
    };
};

export default {
    templateUrl: View,
    bindings: {
        posts: "<"
    },
    controller: ["$location", Controller]
};