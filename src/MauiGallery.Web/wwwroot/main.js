import { dotnet } from './_framework/dotnet.js';

globalThis.mauiGallery = {
    // The DOM interfaces an element implements, for the native view badge and inspector (Platforms/Web/DomInfo.cs).
    prototypeChain: element => {
        const names = [];
        for (let p = Object.getPrototypeOf(element); p && p.constructor !== Node; p = Object.getPrototypeOf(p)) {
            names.push(p.constructor.name);
        }
        return names.join('\n');
    },
};

const { runMain } = await dotnet.create();
await runMain();
document.getElementById('maui-loading')?.remove();
