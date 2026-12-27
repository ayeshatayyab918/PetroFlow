
export function downloadCsv(fileName, rows) {
    if (!Array.isArray(rows) || rows.length === 0) {
        throw new Error("There is no report data to export.");
    }

    const escapeCell = (value) => {
        const text = String(value ?? "");
        return `"${text.replace(/"/g, '""')}"`;
    };

    const csv = rows
        .map(row => row.map(escapeCell).join(","))
        .join("\r\n");

    // UTF-8 BOM helps Excel display CSV text correctly.
    const blob = new Blob(["\uFEFF", csv], {
        type: "text/csv;charset=utf-8;"
    });

    const url = URL.createObjectURL(blob);
    const link = document.createElement("a");

    link.href = url;
    link.download = fileName;

    document.body.appendChild(link);
    link.click();
    link.remove();

    setTimeout(() => URL.revokeObjectURL(url), 1000);
}
