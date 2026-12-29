const fs = require('node:fs');
const path = require('node:path');
const read = file => fs.readFileSync(path.join(__dirname, file), 'utf8');
const template = read('app.html');
const license = read('node_modules/three/LICENSE');
const library = read('node_modules/three/build/three.min.js');

for (const marker of ['/*LICENSE*/', '/*LIB*/']) {
  if (template.split(marker).length !== 2) throw new Error('Expected one ' + marker);
}
const page = template
  .replace('/*LICENSE*/', () => '/*' + license + '*/')
  .replace('/*LIB*/', () => library.replace(/<\/script/gi, '<\\/script'));
fs.writeFileSync(path.join(__dirname, 'index.html'), page);
console.log('Built index.html (' + Buffer.byteLength(page) + ' bytes)');
