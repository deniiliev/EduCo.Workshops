const fs = require("fs");
const path = require("path");

const root = path.resolve(__dirname, "..");
const srcFile = path.join(root, "src", "workshop", "educo_workshop.form.js");
const distDir = path.join(root, "dist");
const distFile = path.join(distDir, "educo_workshop.form.js");

function ensureDir(p) {
    if (!fs.existsSync(p)) fs.mkdirSync(p, { recursive: true });
}

if (!fs.existsSync(srcFile)) {
    console.error("ERROR: Source JS not found:", srcFile);
    process.exit(1);
}

ensureDir(distDir);
fs.copyFileSync(srcFile, distFile);

console.log("Built webresource:");
console.log("  from:", srcFile);
console.log("  to  :", distFile);
