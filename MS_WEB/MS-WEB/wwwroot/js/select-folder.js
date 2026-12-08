window.selectFolderAndReadTextFiles = async function () {
    return new Promise((resolve) => {
        let input = document.createElement("input");
        input.type = "file";
        input.webkitdirectory = true;
        input.multiple = true;
        input.accept = ".txt"; 

        input.onchange = async (event) => {
            let files = event.target.files;
            let fileContents = [];
            let folderPath = files[0]?.webkitRelativePath.split("/")[0];

            for (let file of files) {
                if (file.name.toLowerCase().endsWith(".txt") && file.size <= 1000 * 1024) { // Check file extension and size (≤ 1000KB)
                    let content = await file.text();
                    fileContents.push({ name: file.name, content: content });
                }
            }

            resolve({ folderPath, fileContents });
        };

        input.click();

        input.oncancel = () => {
            resolve({ folderPath: "", fileContents: [] });
        };

        input.onclose = () => {
            resolve({ folderPath: "", fileContents: [] });
        };
    });
};
