pipeline {
  agent {
    kubernetes {
      yaml """
apiVersion: v1
kind: Pod
spec:
  containers:
  - name: kaniko
    image: gcr.io/kaniko-project/executor:debug:latest
    command:
    - cat
    tty: true
    volumeMounts:
    - name: docker-config
      mountPath: /kaniko/.docker/config.json
      subPath: .dockerconfigjson
      readOnly: true
  volumes:
  - name: docker-config
    secret:
      secretName: dockerhub-creds
"""
    }
  }

  stages {
    stage('Checkout Code') {
      steps {
        checkout scm
      }
    }

    stage('Build & Push Docker Image') {
      steps {
        container('kaniko') {
          sh """
            /kaniko/executor \
              --context=\$(pwd) \
              --dockerfile=Dockerfile \
              --destination=mubashirjamy/googlebooks:\${BUILD_NUMBER} \
              --destination=mubashirjamy/googlebooks:latest \
              --skip-tls-verify \
              --verbosity info
          """
        }
      }
    }
  }
}
