CREATE TABLE [dbo].[Comment]
(
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Body] NVARCHAR(MAX) NOT NULL,
    [Author] NVARCHAR(200) NOT NULL,
    [CreatedAt] DATETIME NOT NULL,
    [PostId] INT NOT NULL, 
    CONSTRAINT [FK_Comment_Post] FOREIGN KEY ([PostId]) REFERENCES [Post]([Id])
)
