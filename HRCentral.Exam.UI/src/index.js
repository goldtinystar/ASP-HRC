import angular from 'angular'
import angularRoute from 'angular-route'
import postList from './post-list.js'
import post from './post.js'
import author from './author.js'

const app = angular.module('exam', [angularRoute]);
const baseUrl = 'https://localhost:7241'

app.component('postList', postList);
app.component('post', post);
app.component('author', author);

app.config(['$routeProvider', '$locationProvider', '$httpProvider', function ($routeProvider, $locationProvider, $httpProvider) {

    $httpProvider.interceptors.push(function () {
        return {
            request: function (config) {
                config.url = config.url.replace('~', baseUrl);

                return config;
            }
        };
    });

    $routeProvider.when('/', {
        template: '<post-list posts="$resolve.posts"></post-list>',
        resolve: {
            posts: ['$http', function ($http) {
                return $http.get("~/post").then(function (response) { return response.data; });
            }]
        }
    }).when('/post/:id', {
        template: '<post post="$resolve.post"><post>',
        resolve: {
            post: ['$http', '$route', function ($http, $route) {
                return $http.get("~/post/" + $route.current.params.id).then(function (response) { return response.data; });
            }]
        }
    }).when('/author/:name', {
        template: '<author comments="$resolve.comments"></author>',
        resolve: {
            comments: ['$http', '$route', function ($http, $route) {
                return $http.get("~/author/" + $route.current.params.name).then(function (response) { return response.data; });
            }]
        }
    }).otherwise({
        template: 'Not Found'
    });

    $locationProvider.html5Mode({ enabled: true, requireBase: false });
}]);

app.run();