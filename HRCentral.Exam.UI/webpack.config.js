const path = require('path');

module.exports = {
    mode: 'development', // or 'production'
    entry: './src/index.js',
    output: {
        filename: 'main.js',
        path: path.resolve(__dirname, 'wwwroot', 'dist'),
    },
    module: {
        rules: [
            {
                test: /\.(png|jpg|gif|svg|woff|woff2|eot|ttf|otf|html)$/,
                use: [
                    {
                        loader: 'file-loader',
                        options: {
                            name: '[name].[ext]?v=[hash]', // Example: image.abc123def.png
                            outputPath: 'assets/',      // Output files to 'dist/assets/'
                            publicPath: '/dist/assets/',     // Public URL prefix for assets
                        },
                    },
                ],
            }
        ]
    }
};