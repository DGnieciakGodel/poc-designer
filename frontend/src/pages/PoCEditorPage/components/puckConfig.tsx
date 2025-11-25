import type { Config } from '@measured/puck'

// Component props types
type HeadingBlockProps = {
  text: string
  level: '1' | '2' | '3' | '4' | '5' | '6'
}

type TextBlockProps = {
  text: string
  align: 'left' | 'center' | 'right'
}

type ButtonBlockProps = {
  text: string
  href: string
  variant: 'primary' | 'secondary' | 'outline'
}

type ImageBlockProps = {
  src: string
  alt: string
  width: string
}

type DividerBlockProps = {
  spacing: 'small' | 'medium' | 'large'
}

type ContainerBlockProps = {
  padding: 'none' | 'small' | 'medium' | 'large'
  backgroundColor: string
  content: any[]
}

type ColumnsBlockProps = {
  columns: number
  gap: 'small' | 'medium' | 'large'
  leftColumn: any[]
  rightColumn: any[]
}

// All component types
export type PuckComponents = {
  HeadingBlock: HeadingBlockProps
  TextBlock: TextBlockProps
  ButtonBlock: ButtonBlockProps
  ImageBlock: ImageBlockProps
  DividerBlock: DividerBlockProps
  ContainerBlock: ContainerBlockProps
  ColumnsBlock: ColumnsBlockProps
}

// Puck configuration
export const puckConfig: Config<PuckComponents> = {
  categories: {
    typography: {
      title: 'Typography',
      components: ['HeadingBlock', 'TextBlock'],
    },
    interactive: {
      title: 'Interactive',
      components: ['ButtonBlock'],
    },
    media: {
      title: 'Media',
      components: ['ImageBlock'],
    },
    layout: {
      title: 'Layout',
      components: ['DividerBlock', 'ContainerBlock', 'ColumnsBlock'],
    },
  },
  components: {
    HeadingBlock: {
      label: 'Heading',
      fields: {
        text: {
          type: 'text',
          label: 'Text',
        },
        level: {
          type: 'select',
          label: 'Level',
          options: [
            { label: 'H1', value: '1' },
            { label: 'H2', value: '2' },
            { label: 'H3', value: '3' },
            { label: 'H4', value: '4' },
            { label: 'H5', value: '5' },
            { label: 'H6', value: '6' },
          ],
        },
      },
      defaultProps: {
        text: 'Heading',
        level: '2',
      },
      render: ({ text, level }) => {
        const Tag = `h${level}` as 'h1' | 'h2' | 'h3' | 'h4' | 'h5' | 'h6'
        return <Tag style={{ margin: '0.5em 0' }}>{text}</Tag>
      },
    },
    TextBlock: {
      label: 'Text',
      fields: {
        text: {
          type: 'textarea',
          label: 'Text',
        },
        align: {
          type: 'radio',
          label: 'Alignment',
          options: [
            { label: 'Left', value: 'left' },
            { label: 'Center', value: 'center' },
            { label: 'Right', value: 'right' },
          ],
        },
      },
      defaultProps: {
        text: 'Enter your text here',
        align: 'left',
      },
      render: ({ text, align }) => {
        return (
          <p
            style={{
              textAlign: align,
              margin: '0.5em 0',
              lineHeight: '1.6',
            }}
          >
            {text}
          </p>
        )
      },
    },
    ButtonBlock: {
      label: 'Button',
      fields: {
        text: {
          type: 'text',
          label: 'Button Text',
        },
        href: {
          type: 'text',
          label: 'Link URL',
        },
        variant: {
          type: 'radio',
          label: 'Variant',
          options: [
            { label: 'Primary', value: 'primary' },
            { label: 'Secondary', value: 'secondary' },
            { label: 'Outline', value: 'outline' },
          ],
        },
      },
      defaultProps: {
        text: 'Click me',
        href: '#',
        variant: 'primary',
      },
      render: ({ text, href, variant }) => {
        const styles: Record<string, React.CSSProperties> = {
          primary: {
            backgroundColor: '#667eea',
            color: 'white',
            border: 'none',
          },
          secondary: {
            backgroundColor: '#718096',
            color: 'white',
            border: 'none',
          },
          outline: {
            backgroundColor: 'transparent',
            color: '#667eea',
            border: '2px solid #667eea',
          },
        }

        return (
          <a
            href={href}
            style={{
              display: 'inline-block',
              padding: '0.75rem 1.5rem',
              borderRadius: '0.375rem',
              textDecoration: 'none',
              fontWeight: '500',
              cursor: 'pointer',
              transition: 'all 0.2s',
              margin: '0.5em 0',
              ...styles[variant],
            }}
          >
            {text}
          </a>
        )
      },
    },
    ImageBlock: {
      label: 'Image',
      fields: {
        src: {
          type: 'text',
          label: 'Image URL',
        },
        alt: {
          type: 'text',
          label: 'Alt Text',
        },
        width: {
          type: 'text',
          label: 'Width (e.g., 100%, 300px)',
        },
      },
      defaultProps: {
        src: 'https://via.placeholder.com/600x400',
        alt: 'Placeholder image',
        width: '100%',
      },
      render: ({ src, alt, width }) => {
        return (
          <img
            src={src}
            alt={alt}
            style={{
              width,
              height: 'auto',
              display: 'block',
              margin: '0.5em 0',
            }}
          />
        )
      },
    },
    DividerBlock: {
      label: 'Divider',
      fields: {
        spacing: {
          type: 'radio',
          label: 'Spacing',
          options: [
            { label: 'Small', value: 'small' },
            { label: 'Medium', value: 'medium' },
            { label: 'Large', value: 'large' },
          ],
        },
      },
      defaultProps: {
        spacing: 'medium',
      },
      render: ({ spacing }) => {
        const spacingMap = {
          small: '1rem',
          medium: '2rem',
          large: '3rem',
        }

        return (
          <hr
            style={{
              border: 'none',
              borderTop: '1px solid #e2e8f0',
              margin: `${spacingMap[spacing]} 0`,
            }}
          />
        )
      },
    },
    ContainerBlock: {
      label: 'Container',
      fields: {
        padding: {
          type: 'radio',
          label: 'Padding',
          options: [
            { label: 'None', value: 'none' },
            { label: 'Small', value: 'small' },
            { label: 'Medium', value: 'medium' },
            { label: 'Large', value: 'large' },
          ],
        },
        backgroundColor: {
          type: 'text',
          label: 'Background Color (hex)',
        },
        content: {
          type: 'slot',
          label: 'Content',
        },
      },
      defaultProps: {
        padding: 'medium',
        backgroundColor: '#f7fafc',
        content: [],
      },
      render: ({ padding, backgroundColor, content: Content }) => {
        const paddingMap = {
          none: '0',
          small: '1rem',
          medium: '2rem',
          large: '3rem',
        }

        return (
          <div
            style={{
              padding: paddingMap[padding],
              backgroundColor,
              borderRadius: '0.5rem',
              margin: '0.5em 0',
            }}
          >
            <Content />
          </div>
        )
      },
    },
    ColumnsBlock: {
      label: '2 Columns',
      fields: {
        columns: {
          type: 'number',
          label: 'Columns',
          min: 2,
          max: 2,
        },
        gap: {
          type: 'radio',
          label: 'Gap',
          options: [
            { label: 'Small', value: 'small' },
            { label: 'Medium', value: 'medium' },
            { label: 'Large', value: 'large' },
          ],
        },
        leftColumn: {
          type: 'slot',
          label: 'Left Column',
        },
        rightColumn: {
          type: 'slot',
          label: 'Right Column',
        },
      },
      defaultProps: {
        columns: 2,
        gap: 'medium',
        leftColumn: [],
        rightColumn: [],
      },
      render: ({ gap, leftColumn: LeftColumn, rightColumn: RightColumn }) => {
        const gapMap = {
          small: '1rem',
          medium: '2rem',
          large: '3rem',
        }

        return (
          <div
            style={{
              display: 'grid',
              gridTemplateColumns: '1fr 1fr',
              gap: gapMap[gap],
              margin: '0.5em 0',
            }}
          >
            <div>
              <LeftColumn />
            </div>
            <div>
              <RightColumn />
            </div>
          </div>
        )
      },
    },
  },
}
