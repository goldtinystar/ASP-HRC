CREATE TABLE [dbo].[CommentAttachment]
(
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [CommentId] INT NOT NULL,
    [FileName] NVARCHAR(256) NOT NULL,
    [ContentType] NVARCHAR(100) NOT NULL,
    [StoragePath] NVARCHAR(512) NOT NULL,
    CONSTRAINT [FK_CommentAttachment_Comment]
        FOREIGN KEY ([CommentId]) REFERENCES [Comment]([Id])
);

CREATE INDEX [IX_CommentAttachment_CommentId]
    ON [dbo].[CommentAttachment]([CommentId]);
