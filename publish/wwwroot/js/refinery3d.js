
import * as THREE from "https://cdn.jsdelivr.net/npm/three@0.180.0/build/three.module.js";

const instances = new WeakMap();

export function init(container, dotNetReference) {
    if (!container || instances.has(container)) return;

    const scene = new THREE.Scene();
    scene.background = new THREE.Color(0x101d30);

    const camera = new THREE.PerspectiveCamera(
        45,
        container.clientWidth / container.clientHeight,
        0.1,
        1000
    );

    const defaultPosition = new THREE.Vector3(15, 12, 19);
    camera.position.copy(defaultPosition);
    camera.lookAt(0, 2, 0);

    const renderer = new THREE.WebGLRenderer({ antialias: true });
    renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
    renderer.setSize(container.clientWidth, container.clientHeight);
    renderer.shadowMap.enabled = true;
    renderer.shadowMap.type = THREE.PCFSoftShadowMap;
    renderer.outputColorSpace = THREE.SRGBColorSpace;

    container.appendChild(renderer.domElement);

    scene.add(new THREE.HemisphereLight(0xffffff, 0x33445c, 2));

    const sunlight = new THREE.DirectionalLight(0xffffff, 3);
    sunlight.position.set(10, 20, 10);
    sunlight.castShadow = true;
    scene.add(sunlight);

    const blue = new THREE.MeshStandardMaterial({
        color: 0x397ca5,
        metalness: 0.7,
        roughness: 0.3
    });

    const silver = new THREE.MeshStandardMaterial({
        color: 0xaebdca,
        metalness: 0.8,
        roughness: 0.25
    });

    const orange = new THREE.MeshStandardMaterial({
        color: 0xe68a32,
        metalness: 0.55,
        roughness: 0.35
    });

    const dark = new THREE.MeshStandardMaterial({
        color: 0x263b50,
        metalness: 0.6,
        roughness: 0.4
    });

    const groundMaterial = new THREE.MeshStandardMaterial({
        color: 0x26394c,
        roughness: 0.9
    });

    const selectable = [];

    function addMesh(geometry, material, position, name, description) {
        const mesh = new THREE.Mesh(geometry, material);

        mesh.position.set(...position);
        mesh.castShadow = true;
        mesh.receiveShadow = true;

        mesh.userData = { name, description };

        scene.add(mesh);
        selectable.push(mesh);

        return mesh;
    }

    function addBox(x, y, z, w, h, d, material, name, description) {
        return addMesh(
            new THREE.BoxGeometry(w, h, d),
            material,
            [x, y, z],
            name,
            description
        );
    }

    function addCylinder(x, y, z, radius, height, material, name, description) {
        return addMesh(
            new THREE.CylinderGeometry(radius, radius, height, 32),
            material,
            [x, y, z],
            name,
            description
        );
    }

    function addPipe(start, end, radius, material, name) {
        const direction = new THREE.Vector3().subVectors(end, start);

        const pipe = new THREE.Mesh(
            new THREE.CylinderGeometry(radius, radius, direction.length(), 12),
            material
        );

        pipe.position.copy(start).add(end).multiplyScalar(0.5);
        pipe.quaternion.setFromUnitVectors(
            new THREE.Vector3(0, 1, 0),
            direction.clone().normalize()
        );

        pipe.userData = {
            name,
            description: "Illustrative pipeline connection in the refinery model."
        };

        scene.add(pipe);
        selectable.push(pipe);
    }

    // Ground
    const ground = new THREE.Mesh(
        new THREE.PlaneGeometry(35, 30),
        groundMaterial
    );

    ground.rotation.x = -Math.PI / 2;
    ground.position.y = -0.15;
    ground.receiveShadow = true;
    scene.add(ground);

    const grid = new THREE.GridHelper(35, 35, 0x52718e, 0x344d66);
    grid.position.y = -0.12;
    scene.add(grid);

    // Main refinery building
    addBox(
        0, 1.5, -4, 8, 3, 4,
        dark,
        "Processing Building",
        "Main conceptual refinery processing building."
    );

    // Processing towers
    addCylinder(
        -4, 3.5, 1, 0.8, 7, silver,
        "Processing Tower A",
        "Conceptual vertical processing tower."
    );

    addCylinder(
        -1.5, 4, 1, 0.65, 8, blue,
        "Processing Tower B",
        "Conceptual processing tower."
    );

    addCylinder(
        2, 3, 1, 0.9, 6, silver,
        "Processing Tower C",
        "Conceptual processing tower."
    );

    // Tower tops
    addCylinder(-4, 7.1, 1, 0.45, 0.35, orange, "Tower A Top", "Tower structure detail.");
    addCylinder(-1.5, 8.1, 1, 0.4, 0.35, orange, "Tower B Top", "Tower structure detail.");
    addCylinder(2, 6.1, 1, 0.5, 0.35, orange, "Tower C Top", "Tower structure detail.");

    // Storage tanks
    function addTank(x, z, radius, height, name) {
        addCylinder(
            x, height / 2, z, radius, height,
            silver,
            name,
            "Conceptual petroleum storage tank."
        );

        const dome = addMesh(
            new THREE.SphereGeometry(radius, 32, 16, 0, Math.PI * 2, 0, Math.PI / 2),
            blue,
            [x, height, z],
            name + " Roof",
            "Illustrative tank roof."
        );

        dome.scale.y = 0.55;
    }

    addTank(5, -3, 1.4, 2.4, "Storage Tank 1");
    addTank(8, -3, 1.4, 2.4, "Storage Tank 2");
    addTank(5, 1, 1.1, 2, "Storage Tank 3");
    addTank(8, 1, 1.1, 2, "Storage Tank 4");

    // Chimney
    addCylinder(
        -6, 3.5, -4, 0.55, 7, orange,
        "Industrial Chimney",
        "Illustrative refinery chimney."
    );

    // Pipelines
    addPipe(
        new THREE.Vector3(-4, 1, 1),
        new THREE.Vector3(-4, 1, -3),
        0.12, orange, "Pipeline A"
    );

    addPipe(
        new THREE.Vector3(-1.5, 2, 1),
        new THREE.Vector3(5, 2, 1),
        0.13, orange, "Pipeline B"
    );

    addPipe(
        new THREE.Vector3(2, 1.5, 1),
        new THREE.Vector3(8, 1.5, 1),
        0.13, blue, "Pipeline C"
    );

    // Camera controls
    let dragging = false;
    let previousX = 0;
    let previousY = 0;
    let rotationY = Math.atan2(camera.position.x, camera.position.z);
    let rotationX = 0;

    const raycaster = new THREE.Raycaster();
    const pointer = new THREE.Vector2();

    let pointerStartX = 0;
    let pointerStartY = 0;

    function pointerDown(event) {
        dragging = true;
        previousX = event.clientX;
        previousY = event.clientY;
        pointerStartX = event.clientX;
        pointerStartY = event.clientY;

        renderer.domElement.setPointerCapture(event.pointerId);
    }

    function pointerMove(event) {
        if (!dragging) return;

        rotationY += (event.clientX - previousX) * 0.008;
        rotationX += (event.clientY - previousY) * 0.004;

        rotationX = Math.max(-0.7, Math.min(0.7, rotationX));

        previousX = event.clientX;
        previousY = event.clientY;

        updateCamera();
    }

    function updateCamera() {
        const distance = camera.position.distanceTo(new THREE.Vector3(0, 2, 0));

        camera.position.x = distance * Math.cos(rotationX) * Math.sin(rotationY);
        camera.position.z = distance * Math.cos(rotationX) * Math.cos(rotationY);
        camera.position.y = 2 + distance * Math.sin(rotationX);

        camera.lookAt(0, 2, 0);
    }

    function pointerUp(event) {
        if (!dragging) return;

        dragging = false;

        const moved = Math.hypot(
            event.clientX - pointerStartX,
            event.clientY - pointerStartY
        );

        if (moved < 6) {
            selectObject(event);
        }
    }

    function selectObject(event) {
        const rect = renderer.domElement.getBoundingClientRect();

        pointer.x = ((event.clientX - rect.left) / rect.width) * 2 - 1;
        pointer.y = -((event.clientY - rect.top) / rect.height) * 2 + 1;

        raycaster.setFromCamera(pointer, camera);

        const hits = raycaster.intersectObjects(selectable);

        if (hits.length > 0) {
            const data = hits[0].object.userData;

            dotNetReference.invokeMethodAsync(
                "OnComponentSelected",
                data.name,
                data.description
            );
        }
    }

    function wheel(event) {
        event.preventDefault();

        const direction = camera.position.clone().normalize();

        camera.position.addScaledVector(direction, event.deltaY * 0.008);
        camera.position.clampLength(9, 35);
        camera.lookAt(0, 2, 0);
    }

    function resetCamera() {
        rotationY = Math.atan2(defaultPosition.x, defaultPosition.z);
        rotationX = 0;
        camera.position.copy(defaultPosition);
        camera.lookAt(0, 2, 0);
    }

    function resize() {
        if (!container.clientWidth || !container.clientHeight) return;

        camera.aspect = container.clientWidth / container.clientHeight;
        camera.updateProjectionMatrix();

        renderer.setSize(container.clientWidth, container.clientHeight);
    }

    container.addEventListener("pointerdown", pointerDown);
    container.addEventListener("pointerup", pointerUp);
    container.addEventListener("wheel", wheel, { passive: false });

    window.addEventListener("pointermove", pointerMove);
    window.addEventListener("pointerup", pointerUp);

    const resizeObserver = new ResizeObserver(resize);
    resizeObserver.observe(container);

    let animationId;

    function animate() {
        animationId = requestAnimationFrame(animate);
        renderer.render(scene, camera);
    }

    animate();

    instances.set(container, {
        renderer,
        resizeObserver,
        resetCamera,
        pointerDown,
        pointerMove,
        pointerUp,
        wheel,
        animationId
    });
}

export function reset(container) {
    instances.get(container)?.resetCamera();
}

export function dispose(container) {
    const instance = instances.get(container);
    if (!instance) return;

    cancelAnimationFrame(instance.animationId);
    instance.resizeObserver.disconnect();

    container.removeEventListener("pointerdown", instance.pointerDown);
    container.removeEventListener("pointerup", instance.pointerUp);
    container.removeEventListener("wheel", instance.wheel);

    window.removeEventListener("pointermove", instance.pointerMove);
    window.removeEventListener("pointerup", instance.pointerUp);

    instance.renderer.dispose();

    if (instance.renderer.domElement.parentNode === container) {
        container.removeChild(instance.renderer.domElement);
    }

    instances.delete(container);
}
