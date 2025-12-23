const fs = require("fs");
const path = require("path");
const { execSync } = require("child_process");

const root = path.resolve(__dirname, "..");
const srcFile = path.join(root, "src", "workshop", "educo_workshop.form.js");

if (!fs.existsSync(srcFile)) {
    console.error("ERROR: Source JS not found:", srcFile);
    process.exit(1);
}

console.log("Watching:", srcFile);

fs.watchFile(srcFile, { interval: 400 }, () => {
    try {
        execSync("node ./tools/build.js", { stdio: "inherit", cwd: root });
    } catch (e) {
        // build.js already printed error
    }
});
