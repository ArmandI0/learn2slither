NAME = snake
RID  = linux-x64

all: $(NAME)

$(NAME):
	dotnet publish -c Release -r $(RID) --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ./publish
	cp ./publish/$(NAME) ./$(NAME)

clean:
	rm -rf bin obj publish

fclean: clean
	rm -f $(NAME)

re: fclean all

.PHONY: all clean fclean re