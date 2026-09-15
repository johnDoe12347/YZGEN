import { useState } from "react";

type Props = {
  label: string;
  file: File | null;
  preview: string;
  accept?: string;
  onChange: (file: File | null) => void;
  onRemove: () => void;
};

export default function ImageInput({
  label,
  preview,
  accept = "image/*",
  onChange,
  onRemove,
}: Props) {
  const [inputKey, setInputKey] = useState(Date.now());

  const handleRemove = () => {
    onRemove();
    setInputKey(Date.now());
  };

  const isPdf = accept.includes("pdf");

  return (
    <div style={styles.imageBox}>
      <label style={styles.label}>{label}</label>

      {/* SINGLE INPUT ONLY */}
      <input
        key={inputKey}
        type="file"
        accept={accept}
        style={styles.fileInput}
        onChange={(e) => {
          const file = e.target.files?.[0] || null;
          onChange(file);
        }}
      />

      {/* IMAGE PREVIEW */}
      {preview && !isPdf && (
        <div style={styles.previewWrapper}>
          <img src={preview} style={styles.previewImg} />
          <button type="button" style={styles.removeBtn} onClick={handleRemove}>
            ✕ Remove
          </button>
        </div>
      )}

      {/* PDF PREVIEW */}
      {preview && isPdf && (
        <div style={styles.pdfBox}>
          <a href={preview} target="_blank" rel="noreferrer">
            📄 View PDF
          </a>

          <button type="button" style={styles.removeBtn} onClick={handleRemove}>
            ✕ Remove
          </button>
        </div>
      )}
    </div>
  );
}

const styles: any = {
  imageBox: {
    display: "flex",
    flexDirection: "column",
    gap: "8px",
    padding: "12px",
    border: "2px dashed #cbd5e1",
    borderRadius: "10px",
    background: "#f8fafc",
  },

  fileInput: {
    padding: "6px",
  },

  previewWrapper: {
    position: "relative",
    display: "inline-block",
  },

  previewImg: {
    width: "150px",
    height: "100px",
    objectFit: "cover",
    borderRadius: "8px",
    border: "1px solid #ddd",
  },

  pdfBox: {
    padding: "10px",
    background: "#fff",
    border: "1px solid #ddd",
    borderRadius: "8px",
  },

  removeBtn: {
    marginLeft: "10px",
    background: "rgba(0,0,0,0.7)",
    color: "white",
    border: "none",
    borderRadius: "4px",
    fontSize: "12px",
    cursor: "pointer",
    padding: "2px 6px",
  },

  label: {
    fontSize: "14px",
    fontWeight: "600",
    color: "#374151",
  },
};