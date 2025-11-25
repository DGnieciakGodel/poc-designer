import React from 'react';
import './Loading.css';

export type LoadingVariant = 'spinner' | 'skeleton';

export interface LoadingProps {
  variant?: LoadingVariant;
  size?: 'small' | 'medium' | 'large';
  text?: string;
  fullScreen?: boolean;
  skeletonLines?: number;
}

export const Loading: React.FC<LoadingProps> = ({
  variant = 'spinner',
  size = 'medium',
  text,
  fullScreen = false,
  skeletonLines = 3,
}) => {
  if (variant === 'skeleton') {
    return (
      <div className="skeleton">
        {Array.from({ length: skeletonLines }).map((_, index) => (
          <div key={index} className="skeleton__line" />
        ))}
      </div>
    );
  }

  const spinnerClasses = [
    'spinner',
    `spinner--${size}`,
    fullScreen && 'spinner--fullscreen',
  ]
    .filter(Boolean)
    .join(' ');

  const content = (
    <div className="spinner__wrapper">
      <div className={spinnerClasses} role="status" aria-label="Loading">
        <div className="spinner__circle" />
      </div>
      {text && <p className="spinner__text">{text}</p>}
    </div>
  );

  if (fullScreen) {
    return <div className="spinner-fullscreen-container">{content}</div>;
  }

  return content;
};
